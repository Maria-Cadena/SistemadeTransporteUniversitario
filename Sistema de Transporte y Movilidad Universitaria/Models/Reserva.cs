using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Reserva
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio.")]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        [Required(ErrorMessage = "El asiento es obligatorio.")]
        public long IdAsiento { get; set; }
        [ForeignKey(nameof(IdAsiento))]
        [JsonIgnore]
        public AsientoViaje? AsientoViaje { get; set; }

        [Required(ErrorMessage = "El monto total es obligatorio.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor que 0.")]
        public decimal MontoTotal { get; set; }

        public DateTime FechaReserva { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "El estado de la reserva es obligatorio.")]
        [RegularExpression("pendiente|confirmada|cancelada", ErrorMessage = "Estado inválido.")]
        public string Estado { get; set; } = "pendiente";

        public int? IdPoliticaCancelacion { get; set; }
        [ForeignKey(nameof(IdPoliticaCancelacion))]
        [JsonIgnore]
        public PoliticaCancelacion? PoliticaCancelacion { get;set; }
    }
}
