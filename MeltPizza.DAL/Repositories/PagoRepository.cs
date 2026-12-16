using MeltPizza.DAL.Context;
using MeltPizza.Entity;
using Microsoft.EntityFrameworkCore;

namespace MeltPizza.DAL.Repositories;

public class PagoRepository
{
    private readonly MeltPizzaDbContext _context;

    public PagoRepository(MeltPizzaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Pago>> ObtenerTodosAsync()
    {
        return await _context.Pagos
            .AsNoTracking()
            .Include(p => p.Pedido)
            .OrderByDescending(p => p.FechaHora)
            .ToListAsync();
    }

    public async Task<List<Pago>> ObtenerPorPedidoAsync(int pedidoId)
    {
        return await _context.Pagos
            .AsNoTracking()
            .Include(p => p.Pedido)
            .Where(p => p.PedidoId == pedidoId)
            .OrderBy(p => p.FechaHora)
            .ToListAsync();
    }

    public async Task<List<Pago>> ObtenerPorCajaAsync(int cajaId)
    {
        return await _context.Pagos
            .AsNoTracking()
            .Include(p => p.Pedido)
            .Where(p => p.CajaId == cajaId)
            .OrderByDescending(p => p.FechaHora)
            .ToListAsync();
    }

    public async Task<Pago> RegistrarPagoAsync(Pago pago)
    {
        _context.Pagos.Add(pago);
        await _context.SaveChangesAsync();
        return pago;
    }
}
