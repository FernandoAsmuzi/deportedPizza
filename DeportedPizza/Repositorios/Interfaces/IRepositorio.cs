using DeportedPizza.Models;

namespace DeportedPizza.Repositorios.Interfaces
{
    public interface IRepositorio
    {
        Task<IEnumerable<Pizza>> GetAllAsync();
        Task<Pizza> GetByIdAsync(int id);
        Task AddAsync(Pizza pizza);
        Task UpdateAsync(Pizza pizza);
        Task DeleteAsync(int id);
        Task<bool> DeleteLogicoAsync(int id);
        Task<bool> ActivarAsync(int id);
    }
}
