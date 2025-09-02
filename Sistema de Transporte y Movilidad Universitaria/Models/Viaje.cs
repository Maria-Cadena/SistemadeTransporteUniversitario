using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Viaje
    {
        [Key]
        public Guid Id { get; set; }

        public int? IdHorario { get; set; }
        [ForeignKey(nameof(IdHorario))]
        [JsonIgnore]
        public HorarioRecurrente? Horario { get; set; }

        [Required(ErrorMessage = "La ruta es obligatoria.")]
        public int IdRuta { get; set; }
        [ForeignKey(nameof(IdRuta))]
        [JsonIgnore]
        public Ruta? Ruta { get; set; }

        [Required(ErrorMessage = "El vehículo es obligatorio.")]
        public int IdVehiculo { get; set; }
        [ForeignKey(nameof(IdVehiculo))]
        [JsonIgnore]
        public Vehiculo? Vehiculo { get; set; }

        public long? IdConductor { get; set; }
        [ForeignKey(nameof(IdConductor))]
        [JsonIgnore]
        public Conductor? Conductor { get; set; }
        public int IdTipoViaje { get; set; }
        [ForeignKey(nameof(IdTipoViaje))]
        [JsonIgnore]
        public TipoViaje? TipoViaje { get; set; }

        [Required(ErrorMessage = "La fecha del viaje es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaViaje { get; set; }

        [Required(ErrorMessage = "La hora de salida programada es obligatoria.")]
        [DataType(DataType.Time)]
        public TimeSpan HoraSalidaProgramada { get; set; }

        [DataType(DataType.Time)]
        public TimeSpan? HoraSalidaReal { get; set; }

        [DataType(DataType.Time)]
        public TimeSpan? HoraLlegadaReal { get; set; }

        [Required]
        [StringLength(20)]
        [RegularExpression("^(programado|en_curso|finalizado|cancelado)$", ErrorMessage = "Estado inválido.")]
        public string EstadoViaje { get; set; } = "programado";

        public int? IdCondicionClimatica { get; set; }
        [ForeignKey(nameof(IdCondicionClimatica))]
        [JsonIgnore]
        public CondicionClimatica? CondicionClimatica { get; set; }

    }
}
