using MeltPizza.DAL.Context;
using MeltPizza.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace MeltPizza.DAL.Repositories;

public class PedidoRepository
{
    private readonly MeltPizzaDbContext _context;

    public PedidoRepository(MeltPizzaDbContext context)
    {
        _context = context;
    }

    public async Task<IDbContextTransaction> IniciarTransaccionAsync()
    {
        return await _context.Database.BeginTransactionAsync();
    }

    public async Task<List<Pedido>> ObtenerTodosAsync()
    {
        return await _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.UsuarioRegistro)
            .Include(p => p.DetallePedidos)
                .ThenInclude(d => d.Producto)
            .OrderByDescending(p => p.FechaHoraIngreso)
            .ToListAsync();
    }

    public async Task<Pedido?> ObtenerPorIdAsync(int id)
    {
        return await _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.UsuarioRegistro)
            .Include(p => p.DetallePedidos)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AgregarPedidoAsync(Pedido pedido)
    {
        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task RegistrarMovimientoStockAsync(MovimientoStock movimiento)
    {
        _context.MovimientoStocks.Add(movimiento);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarEstadoAsync(Pedido pedido)
    {
        _context.Pedidos.Update(pedido);
        await _context.SaveChangesAsync();
    }
}