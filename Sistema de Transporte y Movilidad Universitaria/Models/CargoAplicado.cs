using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class CargoAplicado
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "La reserva es obligatoria.")]
        public Guid IdReserva { get; set; }
        [ForeignKey(nameof(IdReserva))]
        [JsonIgnore]
        public Reserva? Reserva { get; set; }

        [Required(ErrorMessage = "El cargo es obligatorio.")]
        public long IdCargo { get; set; }
        [ForeignKey(nameof(IdCargo))]
        [JsonIgnore]
        public CargoAdicional? CargoAdicional { get; set; }
        [Required(ErrorMessage = "El monto del cargo es obligatorio.")]
        [Range(0.01, 9999999999.99, ErrorMessage = "El monto debe ser mayor a 0.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal MontoCargo { get; set; }
    }
}
