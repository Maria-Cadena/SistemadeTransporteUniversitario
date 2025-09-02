using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Resena
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID del usuario es obligatorio.")]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        [Required(ErrorMessage = "El tipo de reseña es obligatorio.")]
        public int IdTipoResena { get; set; }
        [ForeignKey(nameof(IdTipoResena))]
        [JsonIgnore]
        public TipoResena? TipoResena { get; set; }

        [Required(ErrorMessage = "La referencia es obligatoria.")]
        public long ReferenciaId { get; set; }

        [Required(ErrorMessage = "La calificación en estrellas es obligatoria.")]
        [Range(1, 5, ErrorMessage = "La calificación debe estar entre 1 y 5 estrellas.")]
        public int CalificacionEstrellas { get; set; }

        [StringLength(1000, ErrorMessage = "El comentario no puede exceder los 1000 caracteres.")]
        public string? Comentario { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime FechaResena { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;

    }
}
