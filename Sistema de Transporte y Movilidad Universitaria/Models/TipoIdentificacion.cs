using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class TipoIdentificacion
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, MinimumLength = 3)]
        public string Nombre { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
