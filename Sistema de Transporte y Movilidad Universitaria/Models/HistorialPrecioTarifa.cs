using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class HistorialPrecioTarifa
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID de la tarifa es obligatorio.")]
        public int IdTarifa { get; set; }
        [ForeignKey(nameof(IdTarifa))]
        [JsonIgnore]
        public Tarifa? Tarifa { get; set; }

        [Required(ErrorMessage = "El monto anterior es obligatorio.")]
        [Range(0.01, 9999999.99)]
        public decimal MontoAnterior { get; set; }

        [Required(ErrorMessage = "El monto nuevo es obligatorio.")]
        [Range(0.01, 9999999.99)]
        public decimal MontoNuevo { get; set; }

        [Required]
        public DateTime FechaCambio { get; set; } = DateTime.UtcNow;
    }
}
