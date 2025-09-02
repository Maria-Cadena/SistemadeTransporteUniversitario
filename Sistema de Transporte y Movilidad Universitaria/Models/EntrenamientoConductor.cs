using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class EntrenamientoConductor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del entrenamiento es obligatorio.")]
        [StringLength(100, MinimumLength = 3)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La fecha del entrenamiento es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = "disponible";
    }
}
