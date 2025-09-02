using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class DistanciaRuta
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID de ruta es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID de ruta debe ser positivo.")]
        public int IdRuta { get; set; }
        [ForeignKey(nameof(IdRuta))]
        [JsonIgnore]
        public Ruta? Ruta { get; set; }

        [Required(ErrorMessage = "La distancia en kilómetros es obligatoria.")]
        [Range(0.01, 99999.99, ErrorMessage = "La distancia debe estar entre 0.01 y 99999.99 km.")]
        public decimal DistanciaKm { get; set; }
    }
}
