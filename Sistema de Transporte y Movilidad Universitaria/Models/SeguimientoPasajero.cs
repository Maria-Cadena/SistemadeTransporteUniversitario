using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class SeguimientoPasajero
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID del pasajero del viaje es obligatorio.")]
        public Guid IdPasajeroViaje { get; set; }
        [ForeignKey(nameof(IdPasajeroViaje))]
        [JsonIgnore]
        public PasajeroViaje? PasajeroViaje { get;set; }

        [DataType(DataType.DateTime)]
        public DateTime? FechaAbordaje { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? FechaDescenso { get; set; }
    }
}
