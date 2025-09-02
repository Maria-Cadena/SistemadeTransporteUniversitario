using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class CoordenadaZona
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "La zona es obligatoria.")]
        public int IdZonaGeometria { get; set; }
        [ForeignKey(nameof(IdZonaGeometria))]
        [JsonIgnore]
        public ZonaGeografica? ZonaGeografica { get; set; }
        [Required]
        [Column(TypeName = "decimal(10,8)")]
        public decimal Latitud { get; set; }

        [Required]
        [Column(TypeName = "decimal(11,8)")]
        public decimal Longitud { get; set; }

        public int? Orden { get; set; }
    }
}
