using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class AsignacionDocenteCurso
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El Id de la carrera es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El Id de la carrera debe ser válido.")]
        public int IdCurso { get; set; }
        [ForeignKey(nameof(IdCurso))]
        [JsonIgnore]
        public Curso? Curso { get; set; }

        [Required(ErrorMessage = "El Id del docente es obligatorio.")]
        [Range(1, long.MaxValue, ErrorMessage = "El Id del docente debe ser válido.")]
        public long IdDocente { get; set; }
        [ForeignKey(nameof(IdDocente))]
        [JsonIgnore]
        public Docente? Docente { get; set; }
    }
}
