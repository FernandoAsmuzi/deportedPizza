using DeportedPizza.Models;

namespace DeportedPizza.Repositorios.Interfaces
{
    public interface IDeliveryRepositorio
    {
        Task<int> AddAsync(Delivery delivery);
        Task<int> GetPrecio();
        Task UpdateAsync(Delivery delivery);
        Task<Delivery> GetLastDeliveryAsync();
    }

}