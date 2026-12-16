using Microsoft.EntityFrameworkCore;
using MeltPizza.DAL.Context;
using MeltPizza.Entity;

namespace MeltPizza.DAL.Repositories;

public class InsumoRepository
{
    private readonly MeltPizzaDbContext _context;

    public InsumoRepository(MeltPizzaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Insumo>> ObtenerTodosAsync()
    {
        return await _context.Insumos.ToListAsync();
    }

    public async Task<Insumo?> ObtenerPorIdAsync(int id)
    {
        return await _context.Insumos.FindAsync(id);
    }

    public async Task<Insumo> CrearAsync(Insumo insumo)
    {
        _context.Insumos.Add(insumo);
        await _context.SaveChangesAsync();
        return insumo;
    }

    public async Task<Insumo> ActualizarAsync(Insumo insumo)
    {
        _context.Insumos.Update(insumo);
        await _context.SaveChangesAsync();
        return insumo;
    }

    // Actualiza el stock y guarda la auditoría en MovimientoStock en una misma transacción
    public async Task<Insumo> AjustarStockConMovimientoAsync(Insumo insumo, MovimientoStock movimiento)
    {
        _context.Insumos.Update(insumo);
        _context.MovimientoStocks.Add(movimiento);
        await _context.SaveChangesAsync();
        return insumo;
    }

    public async Task<List<MovimientoStock>> ObtenerMovimientosPorInsumoAsync(int insumoId)
    {
        return await _context.MovimientoStocks
            .Include(m => m.Insumo)
            .Include(m => m.Usuario)
            .Include(m => m.Pedido)
            .Where(m => m.InsumoId == insumoId)
            .OrderByDescending(m => m.FechaHora)
            .ToListAsync();
    }
}