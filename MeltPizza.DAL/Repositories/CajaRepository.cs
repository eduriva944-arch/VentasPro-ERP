    using MeltPizza.DAL.Context;
    using MeltPizza.Entity;
    using Microsoft.EntityFrameworkCore;

    namespace MeltPizza.DAL.Repositories;

    public class CajaRepository
    {
        private readonly MeltPizzaDbContext _context;

        public CajaRepository(MeltPizzaDbContext context)
        {
            _context = context;
        }

        public async Task<List<Caja>> ObtenerTodasAsync()
        {
            return await _context.Cajas
                .AsNoTracking()
                .Include(c => c.UsuarioApertura)
                .Include(c => c.UsuarioCierre)
                .Include(c => c.Pagos)
                    .ThenInclude(p => p.Pedido)
                .OrderByDescending(c => c.FechaApertura)
                .ToListAsync();
        }

        public async Task<Caja?> ObtenerPorIdAsync(int id)
        {
            return await _context.Cajas
                .AsNoTracking()
                .Include(c => c.UsuarioApertura)
                .Include(c => c.UsuarioCierre)
                .Include(c => c.Pagos)
                    .ThenInclude(p => p.Pedido)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Caja?> ObtenerCajaAbiertaAsync()
        {
            return await _context.Cajas
                .AsNoTracking()
                .Include(c => c.UsuarioApertura)
                .Include(c => c.UsuarioCierre)
                .Include(c => c.Pagos)
                    .ThenInclude(p => p.Pedido)
                .FirstOrDefaultAsync(c => c.Estado == "Abierta");
        }

        public async Task<Caja> AbrirCajaAsync(Caja caja)
        {
            _context.Cajas.Add(caja);
            await _context.SaveChangesAsync();
            return caja;
        }

        public async Task ActualizarCajaAsync(Caja caja)
        {
            var cajaDb = await _context.Cajas.FindAsync(caja.Id);
            if (cajaDb != null)
            {
                cajaDb.UsuarioCierreId = caja.UsuarioCierreId;
                cajaDb.FechaCierre = caja.FechaCierre;
                cajaDb.MontoFinal = caja.MontoFinal;
                cajaDb.Estado = caja.Estado;
                await _context.SaveChangesAsync();
            }
        }
    }
