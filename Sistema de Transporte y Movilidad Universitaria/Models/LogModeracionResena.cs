using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class LogModeracionResena
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "La reseña es obligatoria.")]
        public long IdResena { get; set; }
        [ForeignKey(nameof(IdResena))]
        [JsonIgnore]
        public Resena? Resena { get; set; }

        [Required(ErrorMessage = "El usuario moderador es obligatorio.")]
        public Guid IdUsuarioModerador { get; set; }
        [ForeignKey(nameof(IdUsuarioModerador))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        [Required(ErrorMessage = "La acción de moderación es obligatoria.")]
        [StringLength(10)]
        [RegularExpression("^(ocultar|eliminar|aprobar)$", ErrorMessage = "La acción debe ser 'ocultar', 'eliminar' o 'aprobar'.")]
        public string Accion { get; set; } = "ocultar";

        [StringLength(1000, ErrorMessage = "La razón no puede exceder los 1000 caracteres.")]
        public string? Razon { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime FechaAccion { get; set; } = DateTime.Now;
    }
}
