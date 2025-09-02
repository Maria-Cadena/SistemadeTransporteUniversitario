using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class AsignacionConductorVehiculo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El ID del viaje es obligatorio.")]
        public Guid IdViaje { get; set; }
        [ForeignKey(nameof(IdViaje))]
        [JsonIgnore]
        public Viaje? Viaje { get; set; }

        [Required(ErrorMessage = "El ID del conductor es obligatorio.")]
        public long IdConductor { get; set; }
        [ForeignKey(nameof(IdConductor))]
        [JsonIgnore]
        public Conductor? Conductor { get; set; }

        [Required(ErrorMessage = "El ID del vehículo es obligatorio.")]
        public int IdVehiculo { get; set; }
        [ForeignKey(nameof(IdVehiculo))]
        [JsonIgnore]
        public Vehiculo? Vehiculo { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? FechaEliminacion { get; set; }
    }
}
