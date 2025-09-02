using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class ZonaGeometria
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la zona es obligatorio.")]
        [StringLength(100, MinimumLength = 3)]
        public string NombreZona { get; set; } = string.Empty;

        public int? IdTipoGeometria { get; set; }
        [ForeignKey(nameof(IdTipoGeometria))]
        [JsonIgnore]
        public TipoGeometria? TipoGeometria { get; set; }
    }
}
