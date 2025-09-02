using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class TransaccionPago
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "La reserva es obligatoria.")]
        public Guid IdReserva { get; set; }
        [ForeignKey(nameof(IdReserva))]
        [JsonIgnore]
        public Reserva? Reserva { get; set; }

        public int? IdProveedorPago { get; set; }
        [ForeignKey(nameof(IdProveedorPago))]
        [JsonIgnore]
        public ProveedorPago? ProveedorPago { get; set; }

        [Required(ErrorMessage = "El monto de la transacción es obligatorio.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor que 0.")]
        public decimal MontoTransaccion { get; set; }

        [Required(ErrorMessage = "El estado de la transacción es obligatorio.")]
        [RegularExpression("pendiente|completado|fallido", ErrorMessage = "Estado inválido.")]
        public string EstadoTransaccion { get; set; } = "pendiente";

        public DateTime FechaTransaccion { get; set; } = DateTime.UtcNow;

        public Guid? IdMetodoPago { get; set; }
        [ForeignKey(nameof(IdMetodoPago))]
        [JsonIgnore]
        public MetodoPago? MetodoPago { get; set; }
    }
}
