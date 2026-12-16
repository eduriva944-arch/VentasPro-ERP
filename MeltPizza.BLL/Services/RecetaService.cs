using MeltPizza.DAL.Repositories;
using MeltPizza.Entity;

namespace MeltPizza.BLL.Services;

public class RecetaService
{
    private readonly RecetaRepository _recetaRepository;
    private readonly ProductoRepository _productoRepository;
    private readonly InsumoRepository _insumoRepository;

    public RecetaService(
        RecetaRepository recetaRepository,
        ProductoRepository productoRepository,
        InsumoRepository insumoRepository)
    {
        _recetaRepository = recetaRepository;
        _productoRepository = productoRepository;
        _insumoRepository = insumoRepository;
    }

    public async Task<List<RecetaDetalleDto>> ListarRecetaDeProductoAsync(int productoId)
    {
        var items = await _recetaRepository.ObtenerPorProductoAsync(productoId);

        return items.Select(r => new RecetaDetalleDto
        {
            ProductoId = r.ProductoId,
            ProductoNombre = r.Producto?.Nombre ?? "Desconocido",
            InsumoId = r.InsumoId,
            InsumoNombre = r.Insumo?.Nombre ?? "Desconocido",
            UnidadMedida = r.Insumo?.UnidadMedida ?? "",
            CantidadRequerida = r.CantidadRequerida
        }).ToList();
    }

    public async Task<RecetaDetalleDto> AgregarOActualizarIngredienteAsync(int productoId, int insumoId, decimal cantidadRequerida)
    {
        if (cantidadRequerida <= 0)
            throw new ArgumentException("La cantidad requerida debe ser mayor a 0.");

        var producto = await _productoRepository.ObtenerPorIdAsync(productoId);
        if (producto == null)
            throw new KeyNotFoundException($"El producto con ID {productoId} no existe.");
        if (!producto.Activo)
            throw new InvalidOperationException($"El producto '{producto.Nombre}' está inactivo y no se le pueden modificar recetas.");

        var insumo = await _insumoRepository.ObtenerPorIdAsync(insumoId);
        if (insumo == null)
            throw new KeyNotFoundException($"El insumo con ID {insumoId} no existe.");
        if (!insumo.Activo)
            throw new InvalidOperationException($"El insumo '{insumo.Nombre}' está inactivo y no puede agregarse a una receta.");

        var existente = await _recetaRepository.ObtenerItemAsync(productoId, insumoId);

        if (existente != null)
        {
            existente.CantidadRequerida = cantidadRequerida;
            await _recetaRepository.ActualizarAsync(existente);
        }
        else
        {
            var nuevo = new RecetaDetalle
            {
                ProductoId = productoId,
                InsumoId = insumoId,
                CantidadRequerida = cantidadRequerida
            };
            await _recetaRepository.AgregarAsync(nuevo);
        }

        var guardado = await _recetaRepository.ObtenerItemAsync(productoId, insumoId)
            ?? throw new InvalidOperationException("No se pudo recuperar el ingrediente guardado de la receta.");

        return new RecetaDetalleDto
        {
            ProductoId = guardado.ProductoId,
            ProductoNombre = guardado.Producto?.Nombre ?? producto.Nombre,
            InsumoId = guardado.InsumoId,
            InsumoNombre = guardado.Insumo?.Nombre ?? insumo.Nombre,
            UnidadMedida = guardado.Insumo?.UnidadMedida ?? insumo.UnidadMedida,
            CantidadRequerida = guardado.CantidadRequerida
        };
    }

    public async Task<bool> QuitarIngredienteAsync(int productoId, int insumoId)
    {
        var existente = await _recetaRepository.ObtenerItemAsync(productoId, insumoId);
        if (existente == null)
            return false;

        await _recetaRepository.EliminarAsync(existente);
        return true;
    }
}