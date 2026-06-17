using System.ComponentModel.DataAnnotations;

namespace ShoppingCartWebForm.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(80, ErrorMessage = "El nombre no debe pasar de 80 caracteres.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "La descripcion es obligatoria.")]
        [StringLength(220, ErrorMessage = "La descripcion no debe pasar de 220 caracteres.")]
        public string Description { get; set; }

        [Required]
        [Range(0.01, 9999.99, ErrorMessage = "El precio debe ser mayor que cero.")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, 999, ErrorMessage = "El stock no puede ser negativo.")]
        public int Stock { get; set; }

        [StringLength(40)]
        public string Category { get; set; }

        [StringLength(500)]
        public string ImageUrl { get; set; }

        public bool IsActive { get; set; }
    }
}
