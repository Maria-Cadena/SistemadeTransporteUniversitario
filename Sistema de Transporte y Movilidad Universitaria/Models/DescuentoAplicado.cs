using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class DescuentoAplicado
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "La reserva es obligatoria.")]
        public Guid IdReserva { get; set; }
        [ForeignKey(nameof(IdReserva))]
        [JsonIgnore]
        public Reserva? Reserva { get; set; }

        [Required(ErrorMessage = "El descuento es obligatorio.")]
        public int IdDescuento { get; set; }
        [ForeignKey(nameof(IdDescuento))]
        [JsonIgnore]
        public Descuento? Descuento { get; set; }

        [Required(ErrorMessage = "El monto del descuento aplicado es obligatorio.")]
        [Range(0.01, 9999999999.99, ErrorMessage = "El monto debe ser mayor a 0.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal MontoDescuento { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
