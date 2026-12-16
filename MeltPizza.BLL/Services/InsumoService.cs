using MeltPizza.DAL.Repositories;
using MeltPizza.Entity;

namespace MeltPizza.BLL.Services;

public class InsumoService
{
    private readonly InsumoRepository _insumoRepository;

    public InsumoService(InsumoRepository insumoRepository)
    {
        _insumoRepository = insumoRepository;
    }

    public async Task<List<InsumoResponseDto>> ListarInsumosAsync(bool incluirInactivos = false)
    {
        var todos = await _insumoRepository.ObtenerTodosAsync();
        var filtrados = incluirInactivos ? todos : todos.Where(i => i.Activo).ToList();
        return filtrados.Select(MapearADto).ToList();
    }

    // Regla de negocio: alerta de insumos que llegaron o bajaron de su Punto de Pedido
    public async Task<List<InsumoResponseDto>> ListarBajoStockAsync()
    {
        var todos = await _insumoRepository.ObtenerTodosAsync();
        return todos
            .Where(i => i.Activo && i.StockActual <= i.PuntoPedido)
            .Select(MapearADto)
            .ToList();
    }

    public async Task<InsumoResponseDto?> ObtenerPorIdAsync(int id)
    {
        var insumo = await _insumoRepository.ObtenerPorIdAsync(id);
        return insumo == null ? null : MapearADto(insumo);
    }

    public async Task<InsumoResponseDto> RegistrarInsumoAsync(CrearInsumoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre del insumo es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.UnidadMedida))
            throw new ArgumentException("La unidad de medida es obligatoria (ej: kg, gr, unidades, ml).");

        if (dto.StockInicial < 0)
            throw new ArgumentException("El stock inicial no puede ser negativo.");

        if (dto.PuntoPedido < 0)
            throw new ArgumentException("El punto de pedido no puede ser negativo.");

        if (dto.StockInicial > 0 && (!dto.UsuarioId.HasValue || dto.UsuarioId.Value <= 0))
            throw new ArgumentException("Si se carga un stock inicial mayor a 0, debe indicarse un UsuarioId válido para registrar el movimiento.");

        var todos = await _insumoRepository.ObtenerTodosAsync();
        var nombreNormalizado = dto.Nombre.Trim().ToLower();

        if (todos.Any(i => i.Nombre.Trim().ToLower() == nombreNormalizado))
            throw new ArgumentException($"Ya existe un insumo llamado '{dto.Nombre.Trim()}'. Si querés sumar mercadería, usá el ajuste de stock.");

        var insumo = new Insumo
        {
            Nombre = dto.Nombre.Trim(),
            UnidadMedida = dto.UnidadMedida.Trim().ToLower(),
            StockActual = dto.StockInicial,
            PuntoPedido = dto.PuntoPedido,
            Activo = true
        };

        var creado = await _insumoRepository.CrearAsync(insumo);

        if (dto.StockInicial > 0 && dto.UsuarioId.HasValue)
        {
            creado.StockActual = 0; // AjustarStockConMovimientoAsync suma la variación sobre StockActual
            var movimiento = new MovimientoStock
            {
                InsumoId = creado.Id,
                UsuarioId = dto.UsuarioId.Value,
                TipoMovimiento = "ENTRADA",
                Cantidad = dto.StockInicial,
                Motivo = "Stock inicial al registrar insumo",
                FechaHora = DateTime.Now
            };
            creado = await _insumoRepository.AjustarStockConMovimientoAsync(creado, movimiento);
        }

        return MapearADto(creado);
    }

    public async Task<InsumoResponseDto> EditarInsumoAsync(int id, EditarInsumoDto dto)
    {
        var existente = await _insumoRepository.ObtenerPorIdAsync(id);

        if (existente == null)
            throw new KeyNotFoundException($"No se encontró el insumo con ID {id}.");

        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre del insumo es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.UnidadMedida))
            throw new ArgumentException("La unidad de medida es obligatoria.");

        if (dto.PuntoPedido < 0)
            throw new ArgumentException("El punto de pedido no puede ser negativo.");

        var todos = await _insumoRepository.ObtenerTodosAsync();
        var nombreNormalizado = dto.Nombre.Trim().ToLower();

        if (todos.Any(i => i.Id != id && i.Nombre.Trim().ToLower() == nombreNormalizado))
            throw new ArgumentException($"Ya existe otro insumo con el nombre '{dto.Nombre.Trim()}'.");

        existente.Nombre = dto.Nombre.Trim();
        existente.UnidadMedida = dto.UnidadMedida.Trim().ToLower();
        existente.PuntoPedido = dto.PuntoPedido;

        // Solo se modifica Activo si viene explícito; nunca se pisa StockActual desde PUT
        if (dto.Activo.HasValue)
            existente.Activo = dto.Activo.Value;

        var actualizado = await _insumoRepository.ActualizarAsync(existente);
        return MapearADto(actualizado);
    }

    // Ajuste rápido de stock (+ para ingreso de compra, - para merma/uso)
    public async Task<InsumoResponseDto> AjustarStockAsync(int id, decimal variacion, int usuarioId, string? motivo = null)
    {
        if (variacion == 0)
            throw new ArgumentException("La variación de stock no puede ser 0.");

        if (usuarioId <= 0)
            throw new ArgumentException("Debe indicar un usuario válido que realiza el movimiento.");

        var existente = await _insumoRepository.ObtenerPorIdAsync(id);
        if (existente == null)
            throw new KeyNotFoundException($"No se encontró el insumo con ID {id}.");

        if (existente.StockActual + variacion < 0)
            throw new ArgumentException($"Stock insuficiente. Stock actual: {existente.StockActual} {existente.UnidadMedida}.");

        existente.StockActual += variacion;

        var movimiento = new MovimientoStock
        {
            InsumoId = id,
            UsuarioId = usuarioId,
            TipoMovimiento = variacion > 0 ? "ENTRADA" : "SALIDA",
            Cantidad = Math.Abs(variacion),
            Motivo = string.IsNullOrWhiteSpace(motivo)
                ? (variacion > 0 ? "Ajuste positivo manual" : "Merma / ajuste negativo manual")
                : motivo,
            FechaHora = DateTime.Now
        };

        var actualizado = await _insumoRepository.AjustarStockConMovimientoAsync(existente, movimiento);
        return MapearADto(actualizado);
    }

    public async Task<List<MovimientoStockDto>> ListarMovimientosPorInsumoAsync(int insumoId)
    {
        var movimientos = await _insumoRepository.ObtenerMovimientosPorInsumoAsync(insumoId);

        return movimientos.Select(m => new MovimientoStockDto
        {
            Id = m.Id,
            InsumoId = m.InsumoId,
            InsumoNombre = m.Insumo?.Nombre ?? "Desconocido",
            UnidadMedida = m.Insumo?.UnidadMedida ?? "",
            UsuarioId = m.UsuarioId,
            UsuarioNombre = m.Usuario != null ? $"{m.Usuario.Nombre} {m.Usuario.Apellido}" : "Sistema",
            PedidoId = m.PedidoId,
            TipoMovimiento = m.TipoMovimiento,
            Cantidad = m.Cantidad,
            Motivo = m.Motivo,
            FechaHora = m.FechaHora
        }).ToList();
    }

    public async Task<bool> ReactivarAsync(int id)
    {
        var existente = await _insumoRepository.ObtenerPorIdAsync(id);
        if (existente == null)
            return false;

        existente.Activo = true;
        await _insumoRepository.ActualizarAsync(existente);
        return true;
    }

    public async Task<bool> EliminarLogicoAsync(int id)
    {
        var existente = await _insumoRepository.ObtenerPorIdAsync(id);
        if (existente == null)
            return false;

        existente.Activo = false;
        await _insumoRepository.ActualizarAsync(existente);
        return true;
    }

    private static InsumoResponseDto MapearADto(Insumo i) => new()
    {
        Id = i.Id,
        Nombre = i.Nombre,
        UnidadMedida = i.UnidadMedida,
        StockActual = i.StockActual,
        PuntoPedido = i.PuntoPedido,
        Activo = i.Activo
    };
    public async Task DesactivarAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID del insumo debe ser mayor a 0.");

        var insumo = await _insumoRepository.ObtenerPorIdAsync(id);
        if (insumo is null)
            throw new KeyNotFoundException($"No se encontró el insumo con ID {id}.");

        insumo.Activo = false;
        await _insumoRepository.ActualizarAsync(insumo);
    }
    public async Task ActivarAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID del insumo debe ser mayor a 0.");

        var insumo = await _insumoRepository.ObtenerPorIdAsync(id);
        if (insumo is null)
            throw new KeyNotFoundException($"No se encontró el insumo con ID {id}.");

        insumo.Activo = true;
        await _insumoRepository.ActualizarAsync(insumo);
    }

}