using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class HorarioExcepcion
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID del horario es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "ID de horario inválido.")]
        public int IdHorario { get; set; }
        [ForeignKey(nameof(IdHorario))]
        [JsonIgnore]
        public HorarioRecurrente? HorarioRecurrente { get; set; }

        [Required(ErrorMessage = "La fecha de excepción es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaExcepcion { get; set; }

        [StringLength(20)]
        [RegularExpression("^(cancelado|reprogramado)?$", ErrorMessage = "El estado debe ser 'cancelado' o 'reprogramado'.")]
        public string? Estado { get; set; }
    }
}
