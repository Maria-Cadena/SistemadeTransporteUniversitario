using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class TipoDocumentoRH
    {
        [Key]
        public int IdTipoDocumentoRh { get; set; }

        [Required(ErrorMessage = "El nombre del tipo de documento es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
