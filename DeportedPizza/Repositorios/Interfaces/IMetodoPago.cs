using DeportedPizza.Models;

namespace DeportedPizza.Repositorios.Interfaces
{
    public interface IMetodoPagoRepositorio
    {
        Task<IEnumerable<MetodoPago>> GetAllAsync();
        Task<MetodoPago> GetByIdAsync(int id);
        Task AddAsync(MetodoPago metodoPago);
        Task UpdateAsync(MetodoPago metodoPago);
        Task DeleteAsync(int id);
    }
}