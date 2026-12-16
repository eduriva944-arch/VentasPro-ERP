using Microsoft.EntityFrameworkCore;
using MeltPizza.DAL.Context;
using MeltPizza.Entity;

namespace MeltPizza.DAL.Repositories;

public class ProductoRepository
{
    private readonly MeltPizzaDbContext _context;

    public ProductoRepository(MeltPizzaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Producto>> ObtenerTodosAsync()
    {
        return await _context.Productos.ToListAsync();
    }

    public async Task<Producto> CrearAsync(Producto producto)

    {

        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return producto;
    }

    public async Task<Producto?> ObtenerPorIdAsync(int id)
    {
        return await _context.Productos.FindAsync(id);
    }

    public async Task<Producto> ActualizarAsync(Producto producto)
    {
        _context.Productos.Update(producto);
        await _context.SaveChangesAsync();
        return producto;
    }
}