using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class LogGPSViaje
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid IdViaje { get; set; }
        [ForeignKey(nameof(IdViaje))]
        [JsonIgnore]
        public Viaje? Viaje { get; set; }

        [Required]
        [Range(-90.0, 90.0, ErrorMessage = "Latitud inválida.")]
        [Column(TypeName = "decimal(10,8)")]
        public decimal Latitud { get; set; }

        [Required]
        [Range(-180.0, 180.0, ErrorMessage = "Longitud inválida.")]
        [Column(TypeName = "decimal(11,8)")]
        public decimal Longitud { get; set; }

        [Required(ErrorMessage = "El timestamp es obligatorio.")]
        public DateTime Timestamp { get; set; }

        [Range(0, 250, ErrorMessage = "La velocidad debe estar entre 0 y 250 km/h.")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal? VelocidadKmh { get; set; }

    }
}
