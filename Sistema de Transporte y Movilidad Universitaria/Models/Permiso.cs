using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Permiso
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del permiso es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre del permiso debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
