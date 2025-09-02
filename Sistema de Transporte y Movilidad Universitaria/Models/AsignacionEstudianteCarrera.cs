using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class AsignacionEstudianteCarrera
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El Id de la carrera es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El Id de la carrera debe ser válido.")]
        public int IdCarrera { get; set; }
        [ForeignKey(nameof(IdCarrera))]
        [JsonIgnore]
        public Carrera? Carrera { get; set; }

        [Required(ErrorMessage = "El Id del estudiante es obligatorio.")]
        [Range(1, long.MaxValue, ErrorMessage = "El Id del estudiante debe ser válido.")]
        public long IdEstudiante { get; set; }
        [ForeignKey(nameof(IdEstudiante))]
        [JsonIgnore]
        public Estudiante? Estudiante { get; set; }
    }
}
