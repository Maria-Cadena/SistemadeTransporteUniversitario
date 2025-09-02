using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class VacacionLicencia
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID de usuario es obligatorio.")]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        [Required(ErrorMessage = "El tipo de ausencia es obligatorio.")]
        public int IdTipoAusencia { get; set; }
        [ForeignKey(nameof (IdTipoAusencia))]
        [JsonIgnore]
        public TipoAusencia? TipoAusencia { get;set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "La fecha de fin es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaFin { get; set; }

        [StringLength(15)]
        [RegularExpression("^(pendiente|aprobada|rechazada)?$", ErrorMessage = "El estado debe ser 'pendiente', 'aprobada' o 'rechazada'.")]
        public string? Estado { get; set; } = "pendiente";
    }
}
