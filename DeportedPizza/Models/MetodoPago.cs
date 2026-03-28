using System.ComponentModel.DataAnnotations;

namespace DeportedPizza.Models
{
    public class MetodoPago
    {
        [Key]
        public int Id { get; set; }
        public string Metodo { get; set; } = string.Empty;

        public List<Pedido> Pedido { get; set; } = new();
    }
}