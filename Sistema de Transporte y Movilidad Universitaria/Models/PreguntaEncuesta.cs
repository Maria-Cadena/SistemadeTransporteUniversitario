using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class PreguntaEncuesta
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "La encuesta es obligatoria.")]
        public long IdEncuesta { get; set; }
        [ForeignKey(nameof(IdEncuesta))]
        public Encuesta? Encuesta { get; set; }

        [Required(ErrorMessage = "El texto de la pregunta es obligatorio.")]
        [StringLength(2000, ErrorMessage = "El texto de la pregunta no puede superar los 2000 caracteres.")]
        public string TextoPregunta { get; set; } = string.Empty;

        [StringLength(20)]
        [RegularExpression("^(abierta|opcion_multiple|escala_likert)$", ErrorMessage = "El tipo de respuesta debe ser 'abierta', 'opcion_multiple' o 'escala_likert'.")]
        public string? TipoRespuesta { get; set; }
        public bool EsActiva { get; set; } = true;
    }
}
