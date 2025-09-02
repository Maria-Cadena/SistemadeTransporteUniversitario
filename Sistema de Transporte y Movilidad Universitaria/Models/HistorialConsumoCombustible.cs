using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class HistorialConsumoCombustible
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID del vehículo es obligatorio.")]
        public int IdVehiculo { get; set; }

        [ForeignKey(nameof(IdVehiculo))]
        [JsonIgnore]
        public Vehiculo? Vehiculo { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "La cantidad de litros es obligatoria.")]
        [Range(0.01, 10000, ErrorMessage = "La cantidad debe estar entre 0.01 y 10,000 litros.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal CantidadLitros { get; set; }

        [Required(ErrorMessage = "El costo total es obligatorio.")]
        [Range(0.01, 1000000, ErrorMessage = "El costo debe estar entre 0.01 y 1,000,000.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal CostoTotal { get; set; }

        [Range(0, 9999999.99, ErrorMessage = "El kilometraje debe ser un número positivo.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? KilometrajeRegistrado { get; set; }

        public int? IdTipoCombustible { get; set; }

        [ForeignKey(nameof(IdTipoCombustible))]
        [JsonIgnore]
        public TipoCombustible? TipoCombustible { get; set; }
    }
}
