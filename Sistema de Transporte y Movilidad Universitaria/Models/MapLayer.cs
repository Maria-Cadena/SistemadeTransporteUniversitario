using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class MapLayer
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la capa es obligatorio.")]
        [StringLength(100, MinimumLength = 3)]
        public string NombreCapa { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Descripcion { get; set; }

        public bool Visibilidad { get; set; } = true;
    }
}
