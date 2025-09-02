using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class CalificacionCriterio
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "La reseña es obligatoria.")]
        public long IdResena { get; set; }
        [ForeignKey(nameof(IdResena))]
        [JsonIgnore]
        public Resena? Resena { get; set; }

        [Required(ErrorMessage = "El criterio es obligatorio.")]
        public int IdCriterio { get; set; }
        [ForeignKey(nameof(IdCriterio))]
        public CriterioCalificacion? CriterioCalificacion { get; set; }

        [Required(ErrorMessage = "La calificación es obligatoria.")]
        [Range(1, 5, ErrorMessage = "La calificación debe estar entre 1 y 5.")]
        public int CalificacionValor { get; set; }
    }
}
