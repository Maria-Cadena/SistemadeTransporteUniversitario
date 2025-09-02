using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class FeatureProperty
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID del feature es obligatorio.")]
        public long IdFeature { get; set; }
        [ForeignKey(nameof(IdFeature))]
        [JsonIgnore]
        public GeoFeature? GeoFeature { get; set; }

        [Required(ErrorMessage = "La clave es obligatoria.")]
        [StringLength(100, MinimumLength = 1)]
        public string Clave { get; set; } = string.Empty;

        public string? Valor { get; set; }
    }
}
