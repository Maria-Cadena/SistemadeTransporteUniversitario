using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class RespuestaEncuesta
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "La pregunta es obligatoria.")]
        public long IdPregunta { get; set; }
        [ForeignKey(nameof(IdPregunta))]
        [JsonIgnore]
        public PreguntaEncuesta? PreguntaEncuesta { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio.")]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }

        [StringLength(2000, ErrorMessage = "La respuesta no puede superar los 2000 caracteres.")]
        public string? ValorRespuesta { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime FechaRespuesta { get; set; } = DateTime.Now;
    }
}
