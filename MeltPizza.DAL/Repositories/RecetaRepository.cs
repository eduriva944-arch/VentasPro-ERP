using MeltPizza.DAL.Context;
using MeltPizza.Entity;
using Microsoft.EntityFrameworkCore;

namespace MeltPizza.DAL.Repositories;

public class RecetaRepository
{
    private readonly MeltPizzaDbContext _context;

    public RecetaRepository(MeltPizzaDbContext context)
    {
        _context = context;
    }

    public async Task<List<RecetaDetalle>> ObtenerPorProductoAsync(int productoId)
    {
        return await _context.RecetaDetalles
            .Include(r => r.Producto)
            .Include(r => r.Insumo)
            .Where(r => r.ProductoId == productoId)
            .ToListAsync();
    }

    public async Task<RecetaDetalle?> ObtenerItemAsync(int productoId, int insumoId)
    {
        return await _context.RecetaDetalles
            .Include(r => r.Producto)
            .Include(r => r.Insumo)
            .FirstOrDefaultAsync(r => r.ProductoId == productoId && r.InsumoId == insumoId);
    }

    public async Task AgregarAsync(RecetaDetalle item)
    {
        _context.RecetaDetalles.Add(item);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(RecetaDetalle item)
    {
        _context.RecetaDetalles.Update(item);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(RecetaDetalle item)
    {
        _context.RecetaDetalles.Remove(item);
        await _context.SaveChangesAsync();
    }
}