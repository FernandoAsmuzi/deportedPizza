using DeportedPizza.Models;

namespace DeportedPizza.Repositorios.Interfaces
{
    public interface IPedidoRepositorio
    {
        Task<int> AddAsync(Pedido pedido);
        Task<List<Pedido>> GetAllAsyncVenta(int ventaId);
        Task<Pedido> GetLastPedidoAsync();
        Task UpdateAsync(Pedido pedido);
    }

}
