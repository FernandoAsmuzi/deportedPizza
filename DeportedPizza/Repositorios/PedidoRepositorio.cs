using DeportedPizza.Data;
using DeportedPizza.Models;
using DeportedPizza.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeportedPizza.Repositorios
{
    public class PedidoRepositorio : IPedidoRepositorio
    {
        private readonly ApplicationDbContext _context;

        public PedidoRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(Pedido pedido)
        {
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
            return pedido.Id;
        }

        public async Task<List<Pedido>> GetAllAsyncVenta(int ventaId)
        {
            return await _context.Pedidos
                .Include(p => p.DetallePedido)
                .ThenInclude(dp => dp.Pizza)
                .Include(p => p.MetodoPago)
                .Where(p => p.Venta.Id == ventaId)
                .ToListAsync();
        }

        public async Task<Pedido> GetLastPedidoAsync()
        {
            return await _context.Pedidos.OrderByDescending(p => p.Id).FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(Pedido pedido)
        {
            _context.Pedidos.Update(pedido);
            await _context.SaveChangesAsync();
        }
    }
}
