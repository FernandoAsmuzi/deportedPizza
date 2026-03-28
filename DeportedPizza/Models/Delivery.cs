using System.ComponentModel.DataAnnotations;

namespace DeportedPizza.Models
{
    public class Delivery
    {
        [Key]
        public int Id { get; set; }
        public int Precio { get; set; }  
    }
}