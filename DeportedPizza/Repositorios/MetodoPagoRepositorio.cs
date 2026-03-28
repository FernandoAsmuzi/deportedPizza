using DeportedPizza.Data;
using DeportedPizza.Models;
using DeportedPizza.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeportedPizza.Repositorios
{
    public class MetodoPagoRepositorio : IMetodoPagoRepositorio
    {
        private readonly ApplicationDbContext _context;

        public MetodoPagoRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MetodoPago>> GetAllAsync()
        {
            return await _context.MetodoPagos.ToListAsync();
        }

        public async Task<MetodoPago> GetByIdAsync(int id)
        {
            return await _context.MetodoPagos.FindAsync(id);
        }

        public async Task AddAsync(MetodoPago metodoPago)
        {
            await _context.MetodoPagos.AddAsync(metodoPago);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(MetodoPago metodoPago)
        {
            _context.MetodoPagos.Update(metodoPago);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var metodoPago = await _context.MetodoPagos.FindAsync(id);
            if (metodoPago != null)
            {
                _context.MetodoPagos.Remove(metodoPago);
                await _context.SaveChangesAsync();
            }
        }
    }
}