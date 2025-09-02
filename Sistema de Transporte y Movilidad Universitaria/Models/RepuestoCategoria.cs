using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class RepuestoCategoria
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "El ID del repuesto es obligatorio.")]
        public int IdRepuesto { get; set; }

        [ForeignKey(nameof(IdRepuesto))]
        [JsonIgnore]
        public Repuesto? Repuesto { get; set; }

        [Required(ErrorMessage = "El ID de la categoría es obligatorio.")]
        public int IdCategoria { get; set; }

        [ForeignKey(nameof(IdCategoria))]
        [JsonIgnore]
        public CategoriaRepuesto? Categoria { get; set; }
    }
}
