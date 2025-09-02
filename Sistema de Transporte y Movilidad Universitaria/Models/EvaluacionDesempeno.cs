using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class EvaluacionDesempeno
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID del usuario es obligatorio.")]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        [Required(ErrorMessage = "La fecha de evaluación es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaEvaluacion { get; set; }

        [Range(1, 10, ErrorMessage = "La calificación debe estar entre 1 y 10.")]
        public int? CalificacionGeneral { get; set; }

        [StringLength(2000, ErrorMessage = "El comentario no debe superar los 2000 caracteres.")]
        public string? Comentarios { get; set; }
    }
}
