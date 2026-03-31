using System.ComponentModel.DataAnnotations;

namespace DeportedPizza.Models
{
    public class Venta
    {
        [Key]
        public int Id { get; set; }
        public decimal Total { get; set; }
        public decimal TotalEfectivo { get; set; }
        public decimal TotalTransferencia { get; set; }
        public decimal TotalOtro { get; set; }
        public DateTime FechaInicio { get; set; } = DeportedPizza.Utilities.TimeHelper.GetArgentinaTime();
        public DateTime FechaFin { get; set; }
        public bool Estado { get; set; } = true;
        public string? Observaciones { get; set; } 
        public List<Pedido> Pedido { get; set; } = new();
    }
}