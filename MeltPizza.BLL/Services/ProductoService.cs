using MeltPizza.DAL.Repositories;
using MeltPizza.Entity;

namespace MeltPizza.BLL.Services;

public class ProductoService
{
    private readonly ProductoRepository _productoRepository;

    public ProductoService(ProductoRepository productoRepository)
    {
        _productoRepository = productoRepository;
    }

    // Por defecto devolvemos solo los activos en el menú (o todos si incluirInactivos es true)
    public async Task<List<ProductoResponseDto>> ListarProductosAsync(bool incluirInactivos = false)
    {
        var todos = await _productoRepository.ObtenerTodosAsync();
        var filtrados = incluirInactivos ? todos : todos.Where(p => p.Activo).ToList();
        return filtrados.Select(MapearADto).ToList();
    }

    public async Task<ProductoResponseDto?> ObtenerPorIdAsync(int id)
    {
        var producto = await _productoRepository.ObtenerPorIdAsync(id);
        return producto == null ? null : MapearADto(producto);
    }

    public async Task<ProductoResponseDto> RegistrarProductoAsync(CrearProductoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre del producto es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Categoria))
            throw new ArgumentException("La categoría del producto es obligatoria.");

        if (dto.Precio <= 0)
            throw new ArgumentException("El precio de venta debe ser mayor a cero.");

        var producto = new Producto
        {
            Nombre = dto.Nombre.Trim(),
            Categoria = dto.Categoria.Trim(),
            Precio = dto.Precio,
            Activo = true
        };

        var creado = await _productoRepository.CrearAsync(producto);
        return MapearADto(creado);
    }

    public async Task<ProductoResponseDto> EditarProductoAsync(int id, EditarProductoDto dto)
    {
        var existente = await _productoRepository.ObtenerPorIdAsync(id);
        if (existente == null)
            throw new KeyNotFoundException($"No se encontró el producto con ID {id}.");

        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre del producto es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Categoria))
            throw new ArgumentException("La categoría del producto es obligatoria.");

        if (dto.Precio <= 0)
            throw new ArgumentException("El precio de venta debe ser mayor a cero.");

        existente.Nombre = dto.Nombre.Trim();
        existente.Categoria = dto.Categoria.Trim();
        existente.Precio = dto.Precio;

        if (dto.Activo.HasValue)
            existente.Activo = dto.Activo.Value;

        var actualizado = await _productoRepository.ActualizarAsync(existente);
        return MapearADto(actualizado);
    }

    public async Task<bool> EliminarLogicoAsync(int id)
    {
        var existente = await _productoRepository.ObtenerPorIdAsync(id);
        if (existente == null)
            return false;

        existente.Activo = false;
        await _productoRepository.ActualizarAsync(existente);
        return true;
    }

    public async Task<bool> ReactivarAsync(int id)
    {
        var existente = await _productoRepository.ObtenerPorIdAsync(id);
        if (existente == null)
            return false;

        existente.Activo = true;
        await _productoRepository.ActualizarAsync(existente);
        return true;
    }

    private static ProductoResponseDto MapearADto(Producto p) => new()
    {
        Id = p.Id,
        Nombre = p.Nombre,
        Categoria = p.Categoria,
        Precio = p.Precio,
        Activo = p.Activo
    };
}