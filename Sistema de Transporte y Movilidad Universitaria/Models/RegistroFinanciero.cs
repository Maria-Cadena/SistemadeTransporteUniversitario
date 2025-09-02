using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class RegistroFinanciero
    {
        [Key]
        public long Id { get; set; }

        public Guid? IdTransaccion { get; set; }
        [ForeignKey(nameof(IdTransaccion))]
        [JsonIgnore]
        public TransaccionPago? TransaccionPago { get; set; }

        public Guid? IdReserva { get; set; }
        [ForeignKey(nameof(IdReserva))]
        [JsonIgnore]
        public Reserva? Reserva { get; set; }
        public int? IdCuentaContable { get; set; }
        [ForeignKey(nameof(IdCuentaContable))]
        [JsonIgnore]
        public CuentaContable? CuentaContable { get; set; }

        [Required(ErrorMessage = "El monto es obligatorio.")]
        [Range(0.01, 9999999999.99, ErrorMessage = "El monto debe ser mayor a 0.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        public int? IdTipoTransaccion { get; set; }
        [ForeignKey(nameof(IdTipoTransaccion))]
        [JsonIgnore]
        public TipoTransaccion? TipoTransaccion { get; set; }
    }
}
