using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class ParadaRealizadaViaje
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public Guid IdViaje { get; set; }
        [ForeignKey(nameof(IdViaje))]
        [JsonIgnore]
        public Viaje? Viaje { get; set; }
        [Required]
        public int IdParada { get; set; }
        [ForeignKey(nameof(IdParada))]
        [JsonIgnore]
        public Parada? Parada { get; set; }

        [DataType(DataType.Time)]
        public TimeSpan? HoraLlegadaReal { get; set; }

        [DataType(DataType.Time)]
        public TimeSpan? HoraSalidaReal { get; set; }
    }
}
