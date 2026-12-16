using MeltPizza.DAL.Repositories;
using MeltPizza.Entity;

namespace MeltPizza.BLL.Services;

public class PedidoService
{
    private readonly PedidoRepository _pedidoRepository;
    private readonly ProductoRepository _productoRepository;
    private readonly RecetaRepository _recetaRepository;
    private readonly InsumoRepository _insumoRepository;

    public PedidoService(
        PedidoRepository pedidoRepository,
        ProductoRepository productoRepository,
        RecetaRepository recetaRepository,
        InsumoRepository insumoRepository)
    {
        _pedidoRepository = pedidoRepository;
        _productoRepository = productoRepository;
        _recetaRepository = recetaRepository;
        _insumoRepository = insumoRepository;
    }

    public async Task<List<PedidoResponseDto>> ListarPedidosAsync()
    {
        var pedidos = await _pedidoRepository.ObtenerTodosAsync();
        return pedidos.Select(MapearADto).ToList();
    }

    public async Task<PedidoResponseDto> ObtenerPorIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID del pedido debe ser mayor a 0.");

        var pedido = await _pedidoRepository.ObtenerPorIdAsync(id)
            ?? throw new KeyNotFoundException(
                $"El pedido con ID {id} no existe.");

        return MapearADto(pedido);
    }

    public async Task<PedidoResponseDto> CrearPedidoAsync(CrearPedidoDto dto)
    {
        if (dto == null)
            throw new ArgumentException("Debe enviar los datos del pedido.");

        if (dto.Items == null || dto.Items.Count == 0)
            throw new ArgumentException(
                "El pedido debe contener al menos un producto.");

        if (dto.UsuarioRegistroId <= 0)
            throw new ArgumentException(
                "Debe indicar un UsuarioRegistroId válido.");

        if (string.IsNullOrWhiteSpace(dto.Canal))
            throw new ArgumentException(
                "Debe indicar el canal del pedido.");

        if (string.IsNullOrWhiteSpace(dto.Modalidad))
            throw new ArgumentException(
                "Debe indicar la modalidad del pedido.");

        var modalidad = dto.Modalidad.Trim();

        if (!modalidad.Equals("Delivery", StringComparison.OrdinalIgnoreCase) &&
            !modalidad.Equals("Retiro", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "La modalidad debe ser Delivery o Retiro.");
        }

        if (modalidad.Equals("Delivery", StringComparison.OrdinalIgnoreCase) &&
            string.IsNullOrWhiteSpace(dto.DireccionEntrega))
        {
            throw new ArgumentException(
                "Los pedidos con modalidad Delivery requieren una dirección de entrega.");
        }
        if (dto.ClienteId.HasValue && dto.ClienteId.Value <= 0)
            throw new ArgumentException("El ClienteId enviado no es válido.");

        if (dto.PlataformaId.HasValue && dto.PlataformaId.Value <= 0)
            throw new ArgumentException("El PlataformaId enviado no es válido.");
        await using var transaccion =
           await _pedidoRepository.IniciarTransaccionAsync();

        try
        {
            var ahora = DateTime.Now;

            var nuevoPedido = new Pedido
            {
                NumeroComanda = $"CMD-{ahora:yyyyMMdd-HHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
                FechaHoraIngreso = ahora,
                Canal = dto.Canal.Trim(),
                Modalidad = modalidad,
                Estado = EstadosPedido.EnPreparacion,
                DireccionEntrega = dto.DireccionEntrega?.Trim(),
                ClienteId = dto.ClienteId,
                UsuarioRegistroId = dto.UsuarioRegistroId,
                PlataformaId = dto.PlataformaId,
                Total = 0
            };

            foreach (var item in dto.Items)
            {
                if (item.ProductoId <= 0)
                    throw new ArgumentException(
                        "El ID del producto debe ser mayor a 0.");

                if (item.Cantidad <= 0)
                    throw new ArgumentException(
                        "La cantidad de cada producto debe ser mayor a 0.");

                var producto = await _productoRepository
                    .ObtenerPorIdAsync(item.ProductoId)
                    ?? throw new KeyNotFoundException(
                        $"El producto con ID {item.ProductoId} no existe.");

                if (!producto.Activo)
                    throw new InvalidOperationException(
                        $"El producto '{producto.Nombre}' está inactivo y no puede venderse.");

                var subtotal = producto.Precio * item.Cantidad;

                nuevoPedido.DetallePedidos.Add(new DetallePedido
                {
                    ProductoId = producto.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = subtotal,
                    Observaciones = item.Observaciones?.Trim()
                });

                nuevoPedido.Total += subtotal;
            }

            await _pedidoRepository.AgregarPedidoAsync(nuevoPedido);

            foreach (var detalle in nuevoPedido.DetallePedidos)
            {
                var receta = await _recetaRepository
                    .ObtenerPorProductoAsync(detalle.ProductoId);

                if (receta.Count == 0)
                {
                    throw new InvalidOperationException(
                        $"El producto con ID {detalle.ProductoId} no tiene una receta cargada.");
                }

                foreach (var ingrediente in receta)
                {
                    if (ingrediente.CantidadRequerida <= 0)
                    {
                        throw new InvalidOperationException(
                            $"La cantidad requerida del insumo {ingrediente.InsumoId} debe ser mayor a 0.");
                    }

                    decimal consumoTotal =
                        ingrediente.CantidadRequerida * detalle.Cantidad;

                    var insumo = await _insumoRepository
                        .ObtenerPorIdAsync(ingrediente.InsumoId)
                        ?? throw new KeyNotFoundException(
                            $"El insumo con ID {ingrediente.InsumoId} no existe.");

                    if (!insumo.Activo)
                    {
                        throw new InvalidOperationException(
                            $"El insumo '{insumo.Nombre}' está inactivo y no puede utilizarse.");
                    }

                    if (insumo.StockActual < consumoTotal)
                    {
                        throw new InvalidOperationException(
                            $"Stock insuficiente de '{insumo.Nombre}'. " +
                            $"Disponible: {insumo.StockActual} {insumo.UnidadMedida}, " +
                            $"Requerido: {consumoTotal} {insumo.UnidadMedida}.");
                    }

                    insumo.StockActual -= consumoTotal;

                    await _insumoRepository.ActualizarAsync(insumo);

                    var movimiento = new MovimientoStock
                    {
                        InsumoId = insumo.Id,
                        UsuarioId = dto.UsuarioRegistroId,
                        PedidoId = nuevoPedido.Id,
                        TipoMovimiento = "SALIDA",
                        Cantidad = consumoTotal,
                        Motivo = $"Consumo por Pedido #{nuevoPedido.Id} ({nuevoPedido.NumeroComanda})",
                        FechaHora = DateTime.Now
                    };

                    await _pedidoRepository
                        .RegistrarMovimientoStockAsync(movimiento);
                }
            }

            var pedidoGuardado = await _pedidoRepository
                .ObtenerPorIdAsync(nuevoPedido.Id)
                ?? throw new InvalidOperationException(
                    "No se pudo recuperar el pedido recién creado.");

            var respuesta = MapearADto(pedidoGuardado);

            await transaccion.CommitAsync();

            return respuesta;
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }

    public async Task<PedidoResponseDto> CambiarEstadoAsync(
        int id,
        string nuevoEstado)
    {
        if (id <= 0)
            throw new ArgumentException(
                "El ID del pedido debe ser mayor a 0.");

        if (string.IsNullOrWhiteSpace(nuevoEstado))
            throw new ArgumentException(
                "El nuevo estado no puede estar vacío.");

        var pedido = await _pedidoRepository.ObtenerPorIdAsync(id)
            ?? throw new KeyNotFoundException(
                $"El pedido con ID {id} no existe.");

        var estadoActual = pedido.Estado.Trim();
        var estadoSolicitado = NormalizarEstadoPedido(nuevoEstado);

        if (estadoActual.Equals(
            estadoSolicitado,
            StringComparison.OrdinalIgnoreCase))
        {
            return MapearADto(pedido);
        }

        if (estadoSolicitado == EstadosPedido.Cancelado)
        {
            if (estadoActual.Equals(EstadosPedido.Entregado, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("No se puede cancelar un pedido ya entregado.");

            await using var transaccion = await _pedidoRepository.IniciarTransaccionAsync();
            try
            {
                foreach (var detalle in pedido.DetallePedidos)
                {
                    var receta = await _recetaRepository.ObtenerPorProductoAsync(detalle.ProductoId);
                    foreach (var ingrediente in receta)
                    {
                        var insumo = await _insumoRepository.ObtenerPorIdAsync(ingrediente.InsumoId);
                        if (insumo == null) continue;

                        var reposicion = ingrediente.CantidadRequerida * detalle.Cantidad;
                        insumo.StockActual += reposicion;
                        await _insumoRepository.ActualizarAsync(insumo);

                        await _pedidoRepository.RegistrarMovimientoStockAsync(new MovimientoStock
                        {
                            InsumoId = insumo.Id,
                            UsuarioId = pedido.UsuarioRegistroId,
                            PedidoId = pedido.Id,
                            TipoMovimiento = "ENTRADA",
                            Cantidad = reposicion,
                            Motivo = $"Reposición por cancelación de Pedido #{pedido.Id} ({pedido.NumeroComanda})",
                            FechaHora = DateTime.Now
                        });
                    }
                }

                pedido.Estado = EstadosPedido.Cancelado;
                await _pedidoRepository.ActualizarEstadoAsync(pedido);
                await transaccion.CommitAsync();
                return MapearADto(pedido);
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        if (estadoActual.Equals(EstadosPedido.EnPreparacion, StringComparison.OrdinalIgnoreCase) &&
            estadoSolicitado == EstadosPedido.Listo)
        {
            pedido.Estado = EstadosPedido.Listo;
            pedido.FechaHoraListo = DateTime.Now;
        }
        else if (estadoActual.Equals(EstadosPedido.Listo, StringComparison.OrdinalIgnoreCase) &&
                 estadoSolicitado == EstadosPedido.EnCamino)
        {
            pedido.Estado = EstadosPedido.EnCamino;
        }
        else if ((estadoActual.Equals(EstadosPedido.Listo, StringComparison.OrdinalIgnoreCase) ||
                  estadoActual.Equals(EstadosPedido.EnCamino, StringComparison.OrdinalIgnoreCase)) &&
                 estadoSolicitado == EstadosPedido.Entregado)
        {
            pedido.Estado = EstadosPedido.Entregado;
            pedido.FechaHoraEntrega = DateTime.Now;
        }
        else
        {
            throw new InvalidOperationException(
                $"No se puede cambiar el estado de '{estadoActual}' a '{estadoSolicitado}'.");
        }

        await _pedidoRepository.ActualizarEstadoAsync(pedido);

        return MapearADto(pedido);
    }

    private static string NormalizarEstadoPedido(string estado)
    {
        var limpio = estado.Trim().Replace(" ", "").ToLowerInvariant();
        return limpio switch
        {
            "pendiente" => EstadosPedido.Pendiente,
            "enpreparacion" => EstadosPedido.EnPreparacion,
            "listo" => EstadosPedido.Listo,
            "encamino" => EstadosPedido.EnCamino,
            "entregado" => EstadosPedido.Entregado,
            "cancelado" => EstadosPedido.Cancelado,
            _ => estado.Trim()
        };
    }

    private static PedidoResponseDto MapearADto(Pedido p)
    {
        return new PedidoResponseDto
        {
            Id = p.Id,
            NumeroComanda = p.NumeroComanda,
            FechaHoraIngreso = p.FechaHoraIngreso,
            FechaHoraListo = p.FechaHoraListo,
            FechaHoraEntrega = p.FechaHoraEntrega,
            Canal = p.Canal,
            Modalidad = p.Modalidad,
            Estado = p.Estado,
            DireccionEntrega = p.DireccionEntrega,
            Total = p.Total,
            ClienteId = p.ClienteId,
            ClienteNombre = p.Cliente != null
                ? $"{p.Cliente.Nombre} {p.Cliente.Apellido}".Trim()
                : null,
            UsuarioRegistroId = p.UsuarioRegistroId,
            UsuarioRegistroNombre = p.UsuarioRegistro != null
                ? $"{p.UsuarioRegistro.Nombre} {p.UsuarioRegistro.Apellido}".Trim()
                : "Desconocido",
            PlataformaId = p.PlataformaId,
            Items = p.DetallePedidos.Select(d => new DetallePedidoResponseDto
            {
                Id = d.Id,
                ProductoId = d.ProductoId,
                ProductoNombre = d.Producto?.Nombre ?? "Desconocido",
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario,
                Subtotal = d.Subtotal,
                Observaciones = d.Observaciones
            }).ToList()
        };
    }
}