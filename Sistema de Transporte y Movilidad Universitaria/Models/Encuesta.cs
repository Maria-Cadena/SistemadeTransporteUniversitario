using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Encuesta
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(255, MinimumLength = 5, ErrorMessage = "El título debe tener entre 5 y 255 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public bool EsActiva { get; set; } = true;

        public int? IdTipoEncuesta { get; set; }
        [ForeignKey(nameof(IdTipoEncuesta))]
        [JsonIgnore]
        public TipoEncuesta? TipoEncuesta { get; set; }
    }
}
