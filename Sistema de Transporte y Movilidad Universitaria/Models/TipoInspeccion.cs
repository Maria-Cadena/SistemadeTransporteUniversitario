using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class TipoInspeccion
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre del tipo de inspección es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; }
    }
}
