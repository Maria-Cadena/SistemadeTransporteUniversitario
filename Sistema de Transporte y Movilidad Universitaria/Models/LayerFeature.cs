using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class LayerFeature
    {
        [Key]
        public int Id { get; set; }
        [Required]

        public int IdLayer { get; set; }
        [ForeignKey(nameof(IdLayer))]
        [JsonIgnore]
        public MapLayer? MapLayer { get; set; }

        [Required]
        public long IdFeature { get; set; }
        [ForeignKey(nameof(IdFeature))]
        [JsonIgnore]
        public GeoFeature? GeoFeature { get; set; }

        public int? Orden { get; set; }
    }
}
