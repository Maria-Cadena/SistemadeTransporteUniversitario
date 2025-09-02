using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class MetodoPago
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El nombre del método de pago es obligatorio.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 50 caracteres.")]
        public string NombreMetodo { get; set; } = string.Empty;
    }
}
