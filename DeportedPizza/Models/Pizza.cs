using System.ComponentModel.DataAnnotations;

namespace DeportedPizza.Models
{
    public class Pizza
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? Nombre { get; set; }

        public string? Descripcion { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Precio_entera { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Precio_media { get; set; }

        public string? Foto { get; set; }

        public bool Activo { get; set; } = true;
    }
}
