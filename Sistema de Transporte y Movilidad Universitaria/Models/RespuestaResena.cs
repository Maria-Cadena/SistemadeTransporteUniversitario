using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class RespuestaResena
    {
        [Key]
        public long Id{ get; set; }

        [Required(ErrorMessage = "La reseña es obligatoria.")]
        public long IdResena { get; set; }
        [ForeignKey(nameof(IdResena))]
        [JsonIgnore]
        public Resena? Resena { get; set; }

        [Required(ErrorMessage = "El ID del usuario staff es obligatorio.")]
        public Guid IdUsuarioStaff { get; set; }
        [ForeignKey(nameof(IdUsuarioStaff))]
        [JsonIgnore]
        public Usuario? Usuario {  get; set; }
        [Required(ErrorMessage = "El comentario de respuesta es obligatorio.")]
        [StringLength(1000, ErrorMessage = "El comentario no puede exceder los 1000 caracteres.")]
        public string ComentarioRespuesta { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        public DateTime FechaRespuesta { get; set; } = DateTime.Now;
    }
}
