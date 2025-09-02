using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class RutaCategoria
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "ID de ruta inválido.")]
        public int IdRuta { get; set; }
        [ForeignKey(nameof(IdRuta))]
        [JsonIgnore]
        public Ruta? Ruta { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "ID de categoría inválido.")]
        public int IdCategoria { get; set; }
        [ForeignKey(nameof(IdCategoria))]
        [JsonIgnore]
        public CategoriaRuta? CategoriaRuta { get; set; }
    }
}
