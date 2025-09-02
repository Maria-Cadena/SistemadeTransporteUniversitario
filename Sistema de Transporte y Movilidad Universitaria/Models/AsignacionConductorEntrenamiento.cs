using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class AsignacionConductorEntrenamiento
    {
        [Key]
        public long Id { get; set; }
        [Required]
        public long IdConductor { get; set; }
        [ForeignKey(nameof(IdConductor))]
        [JsonIgnore]
        public Conductor? Conductor { get; set; }

        [Required]
        public int IdEntrenamiento { get; set; }
        [ForeignKey(nameof(IdEntrenamiento))]
        [JsonIgnore]
        public EntrenamientoConductor? Entrenamiento { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaFinalizacion { get; set; }


    }
}
