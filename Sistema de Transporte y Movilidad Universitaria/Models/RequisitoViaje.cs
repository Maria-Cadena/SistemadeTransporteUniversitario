using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class RequisitoViaje
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La descripción del requisito es obligatoria.")]
        [StringLength(255, MinimumLength = 5, ErrorMessage = "Debe tener entre 5 y 255 caracteres.")]
        public string Descripcion { get; set; } = string.Empty;
    }
}
