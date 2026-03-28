using System.ComponentModel.DataAnnotations;

namespace DeportedPizza.Models
{
    public class DetallePedido
    {
        [Key]
        public int Id { get; set; }
        public int PizzaId { get; set; }
        public int PedidoId { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Subtotal { get; set; }
        public Pizza? Pizza { get; set; }
        public Pedido? Pedido { get; set; }
    }
}