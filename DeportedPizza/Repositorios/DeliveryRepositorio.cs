using DeportedPizza.Data;
using DeportedPizza.Models;
using DeportedPizza.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeportedPizza.Repositorios
{
    public class DeliveryRepositorio : IDeliveryRepositorio
    {
        private readonly ApplicationDbContext _context;

        public DeliveryRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(Delivery delivery)
        {
            _context.Delivery.Add(delivery);
            await _context.SaveChangesAsync();
            return delivery.Id;
        }

        public async Task<int> GetPrecio()
        {
            var delivery = await _context.Delivery.OrderByDescending(d => d.Id).FirstOrDefaultAsync();
            return delivery?.Precio ?? 0;
        }

       public async Task<Delivery> GetLastDeliveryAsync()
        {
            return await _context.Delivery.OrderByDescending(d => d.Id).FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(Delivery delivery)
        {
            var existingDelivery = await _context.Delivery.OrderByDescending(d => d.Id).FirstOrDefaultAsync();
            if (existingDelivery != null)
            {
                existingDelivery.Precio = delivery.Precio;
                _context.Delivery.Update(existingDelivery);
            }
            else
            {
                _context.Delivery.Add(delivery);
            }
            await _context.SaveChangesAsync();
        }
    }
}