using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class GeoFeature
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El tipo de geometría es obligatorio.")]
        [StringLength(10)]
        [RegularExpression("^(Point|LineString|Polygon)$", ErrorMessage = "Tipo de geometría inválido.")]
        public int IdTipoGeometria { get; set; }
        [ForeignKey(nameof(IdTipoGeometria))]
        [JsonIgnore]
        public TipoGeometria? TipoGeometria { get; set; }

        [Required(ErrorMessage = "La geometría es obligatoria.")]
        public string Geometria { get; set; }

        [StringLength(200)]
        public string? NombreFeature { get; set; }

        public string? Descripcion { get; set; }
    }
}
