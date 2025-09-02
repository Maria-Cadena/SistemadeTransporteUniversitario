using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class ReservaHistorialEstado
    {
        [Key]
        public long IdHistorial { get; set; }

        [Required(ErrorMessage = "La reserva es obligatoria.")]
        public Guid IdReserva { get; set; }
        [ForeignKey(nameof(IdReserva))]
        [JsonIgnore]
        public Reserva? Reserva { get; set; }

        [StringLength(50, ErrorMessage = "El estado anterior no puede superar los 50 caracteres.")]
        public string? EstadoAnterior { get; set; }

        [StringLength(50, ErrorMessage = "El estado nuevo no puede superar los 50 caracteres.")]
        public string? EstadoNuevo { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime FechaCambio { get; set; } = DateTime.Now;
    }
}
