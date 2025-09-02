using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class EventoTrafico
    {
        [Key]
        public long Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El ID de ruta debe ser positivo.")]
        public int IdRuta { get; set; }
        [ForeignKey(nameof(IdRuta))]
        [JsonIgnore]
        public Ruta? Ruta { get; set; }

        [Required(ErrorMessage = "La descripción del evento es obligatoria.")]
        [StringLength(255, ErrorMessage = "La descripción no debe superar los 255 caracteres.")]
        public string Descripcion { get; set; }

        [Range(-90, 90, ErrorMessage = "La latitud debe estar entre -90 y 90.")]
        public decimal? Latitud { get; set; }

        [Range(-180, 180, ErrorMessage = "La longitud debe estar entre -180 y 180.")]
        public decimal? Longitud { get; set; }

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
