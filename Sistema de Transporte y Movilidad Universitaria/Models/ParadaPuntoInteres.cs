using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class ParadaPuntoInteres
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdParada { get; set; }
        [JsonIgnore]
        [ForeignKey(nameof(IdParada))]
        public Parada? Parada { get; set; }

        public int IdPuntoInteres { get; set; }
        [ForeignKey(nameof(IdPuntoInteres))]
        [JsonIgnore]
        public PuntoInteres? PuntoInteres { get; set; }
    }
}
