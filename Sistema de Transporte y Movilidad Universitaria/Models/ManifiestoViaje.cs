using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class ManifiestoViaje
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID del viaje es obligatorio.")]
        public Guid IdViaje { get; set; }
        [ForeignKey(nameof(IdViaje))]
        [JsonIgnore]
        public Viaje? Viaje { get; set; }

        [Range(0, 1000, ErrorMessage = "El total de pasajeros debe estar entre 0 y 1000.")]
        public int? TotalPasajeros { get; set; }

        [Range(0, 999999.99)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? TotalRecaudacion { get; set; }
    }
}
