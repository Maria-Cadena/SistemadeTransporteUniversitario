using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Reembolso
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El ID de la transacción es obligatorio.")]
        public Guid IdTransaccion { get; set; }
        [ForeignKey(nameof(IdTransaccion))]
        public TransaccionPago TransaccionPago { get; set; }

        [Required(ErrorMessage = "El monto del reembolso es obligatorio.")]
        [Range(0.01, 9999999999.99, ErrorMessage = "El monto debe ser mayor a 0.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal MontoReembolso { get; set; }

        [Required(ErrorMessage = "El estado del reembolso es obligatorio.")]
        [StringLength(20)]
        [RegularExpression("^(pendiente|completado|fallido)$", ErrorMessage = "El estado debe ser 'pendiente', 'completado' o 'fallido'.")]
        public string EstadoReembolso { get; set; } = "pendiente";

        [DataType(DataType.DateTime)]
        public DateTime FechaReembolso { get; set; } = DateTime.Now;
    }
}
