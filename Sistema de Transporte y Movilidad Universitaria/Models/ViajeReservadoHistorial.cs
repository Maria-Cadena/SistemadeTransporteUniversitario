using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class ViajeReservadoHistorial
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        [Required]
        public Guid IdViaje { get; set; }
        [ForeignKey(nameof(IdViaje))]
        [JsonIgnore]
        public Viaje? Viaje { get; set; }
        [Required]
        public Guid IdReserva { get; set; }
        [ForeignKey(nameof(IdReserva))]
        [JsonIgnore]
        public Reserva? Reserva { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime FechaReserva { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(20)]
        [RegularExpression("^(confirmada|cancelada|usada)$", ErrorMessage = "Estado de reserva inválido.")]
        public string EstadoReserva { get; set; } = "confirmada";
    }
}
