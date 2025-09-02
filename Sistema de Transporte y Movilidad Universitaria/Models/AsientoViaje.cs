using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class AsientoViaje
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public Guid IdViaje { get; set; }
        [ForeignKey(nameof(IdViaje))]
        [JsonIgnore]
        public Viaje? Viaje { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "El número de asiento debe estar entre 1 y 1000.")]
        public int NumeroAsiento { get; set; }

        [Required]
        [StringLength(20)]
        [RegularExpression("^(disponible|reservado|ocupado)$", ErrorMessage = "Estado de asiento inválido.")]
        public string Estado { get; set; } = "disponible";
    }
}
