using DeportedPizza.Data;
using DeportedPizza.Models;
using DeportedPizza.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeportedPizza.Repositorios
{
    public class VentaRepositorio : IVentaRepositorio
    {
        private readonly ApplicationDbContext _context;

        public VentaRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(Venta venta)
        {
            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();
            return venta.Id;
        }

        public async Task<List<Venta>> GetAllAsync()
        {
            return await _context.Ventas.ToListAsync();
        }

        public async Task<Venta> GetByIdAsync(int id)
        {
            return await _context.Ventas.FindAsync(id);
        }

        public async Task<Venta> GetByIdWithPedidosAsync(int id)
        {
            return await _context.Ventas
                .Include(v => v.Pedido)
                    .ThenInclude(p => p.DetallePedido)
                        .ThenInclude(dp => dp.Pizza)
                .FirstOrDefaultAsync(v => v.Id == id);
        }
        
        public async Task<Venta> GetLastVentaAsync()
        {
            return await _context.Ventas.OrderByDescending(v => v.Id).FirstOrDefaultAsync();
        }

        public async Task<Venta> UpdateAsync(Venta venta)
        {
            _context.Ventas.Update(venta);
            await _context.SaveChangesAsync();
            return venta;
        }
    }
}
