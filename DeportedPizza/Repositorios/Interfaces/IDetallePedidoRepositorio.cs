using DeportedPizza.Models;

namespace DeportedPizza.Repositorios.Interfaces
{
    public interface IDetallePedidoRepositorio
    {
        Task<int> AddAsync(DetallePedido detallePedido);
        Task<List<DetallePedido>> GetAllAsync(int pedidoId);
        Task DeleteByPedidoIdAsync(int pedidoId);
    }

}
