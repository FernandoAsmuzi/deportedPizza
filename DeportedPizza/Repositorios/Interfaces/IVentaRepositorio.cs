using DeportedPizza.Models;

namespace DeportedPizza.Repositorios.Interfaces
{
    public interface IVentaRepositorio
    {
        Task<int> AddAsync(Venta venta);
        Task<List<Venta>> GetAllAsync();
        Task<Venta> GetByIdAsync(int id);
        Task<Venta> GetByIdWithPedidosAsync(int id);
        Task<Venta> GetLastVentaAsync();
        Task<Venta> UpdateAsync(Venta venta);
    }
}