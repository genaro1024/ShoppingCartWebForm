using System.ComponentModel.DataAnnotations;

namespace ShoppingCartWebForm.Models
{
    public class CustomerInfo
    {
        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres.")]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ .'-]+$", ErrorMessage = "El nombre solo debe contener letras y espacios.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo valido.")]
        [StringLength(120, ErrorMessage = "El correo no debe pasar de 120 caracteres.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El telefono es obligatorio.")]
        [StringLength(20, MinimumLength = 7, ErrorMessage = "El telefono debe tener entre 7 y 20 caracteres.")]
        [RegularExpression(@"^[0-9+\-\s()]+$", ErrorMessage = "El telefono solo debe contener numeros, espacios o signos + - ( ).")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "La direccion es obligatoria.")]
        [StringLength(220, MinimumLength = 10, ErrorMessage = "La direccion debe tener entre 10 y 220 caracteres.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "La ciudad es obligatoria.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "La ciudad debe tener entre 2 y 60 caracteres.")]
        public string City { get; set; }
    }
}
