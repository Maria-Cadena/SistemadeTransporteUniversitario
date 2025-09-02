using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class HistorialMantenimientoPreventivo
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID del vehículo es obligatorio.")]
        public int IdVehiculo { get; set; }

        [ForeignKey(nameof(IdVehiculo))]
        [JsonIgnore]
        public Vehiculo? Vehiculo { get; set; }

        [Required(ErrorMessage = "La fecha programada es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaProgramada { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaRealizada { get; set; }

        [StringLength(1000, ErrorMessage = "La descripción no debe superar los 1000 caracteres.")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio.")]
        [StringLength(20)]
        [RegularExpression("^(pendiente|completado|retrasado)$", ErrorMessage = "Estado inválido. Use: pendiente, completado o retrasado.")]
        public string Estado { get; set; } = "pendiente";
    }
}
