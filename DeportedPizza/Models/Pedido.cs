using System.ComponentModel.DataAnnotations;

namespace DeportedPizza.Models
{
    public class Pedido
    {
        [Key]
        public int Id { get; set; }
        public DateTime Fecha { get; set; } = DeportedPizza.Utilities.TimeHelper.GetArgentinaTime();

        // DATOS DEL CLIENTE Y DETALLES DE ENTREGA (QUIZAS MAS ADELANTE HAGAMOS TABLA CLIENTE)
        public string? Direccion { get; set; }
        public string? Cliente { get; set; }
        public string? Observaciones { get; set; } 
        
        // AGREGADOS
        public int Delivery { get; set; }
        public string? DetalleAgregado { get; set; }
        public int Agregado { get; set; }
        public int Media { get; set; }
        public decimal Descuento { get; set; }
        public string? DetalleDescuento { get; set; }

        // BOOL DE ENTREGADO Y TOTAL
        public bool Entregado { get; set; } = false;
        public bool Pagado { get; set; } = false;
        public decimal TotalPizza { get; set; }
        public decimal Total { get; set; }

        //BOOL DE ACTIVO
        public bool Activo { get; set; } = true;

        public Venta? Venta { get; set; }
        public int? MetodoPagoId { get; set; }
        public MetodoPago? MetodoPago { get; set; }
        
        public List<DetallePedido> DetallePedido { get; set; } = new();
    }
}