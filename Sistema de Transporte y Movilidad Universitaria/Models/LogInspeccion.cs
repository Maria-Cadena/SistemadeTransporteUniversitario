using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class LogInspeccion
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public int IdVehiculo { get; set; }

        [ForeignKey(nameof(IdVehiculo))]
        [JsonIgnore]
        public Vehiculo? Vehiculo { get; set; }

        [Required(ErrorMessage = "La fecha de inspección es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaInspeccion { get; set; }

        [StringLength(2000, ErrorMessage = "Los resultados no deben exceder los 2000 caracteres.")]
        public string? Resultados { get; set; }

        public bool? EsAprobado { get; set; }

        public int? IdTipoInspeccion { get; set; }

        [ForeignKey(nameof(IdTipoInspeccion))]
        [JsonIgnore]
        public TipoInspeccion? TipoInspeccion { get; set; }
    }
}
