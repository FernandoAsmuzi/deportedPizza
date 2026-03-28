using DeportedPizza.Data;
using DeportedPizza.Models;
using DeportedPizza.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeportedPizza.Repositorios
{
    public class DetallePedidoRepositorio : IDetallePedidoRepositorio
    {
        private readonly ApplicationDbContext _context;

        public DetallePedidoRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(DetallePedido detallePedido)
        {
            _context.DetallePedidos.Add(detallePedido);
            await _context.SaveChangesAsync();
            return detallePedido.Id;
        }

        public async Task<List<DetallePedido>> GetAllAsync(int pedidoId)
        {
            return await _context.DetallePedidos
                .Include(dp => dp.Pizza)
                .Where(dp => dp.PedidoId == pedidoId).ToListAsync();
        }

        public async Task DeleteByPedidoIdAsync(int pedidoId)
        {
            var detalles = await _context.DetallePedidos.Where(dp => dp.PedidoId == pedidoId).ToListAsync();
            _context.DetallePedidos.RemoveRange(detalles);
            await _context.SaveChangesAsync();
        }
    }
}