using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class CoberturaZona
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdZonaGeografica { get; set; }
        [ForeignKey(nameof(IdZonaGeografica))]
        [JsonIgnore]
        public ZonaGeografica? ZonaGeografica { get; set; }

        [Required]
        public int IdMunicipio { get; set; }
        [ForeignKey(nameof(IdMunicipio))]
        [JsonIgnore]
        public Municipio? Municipio { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime? FechaEliminacion { get; set; }
    }
}
