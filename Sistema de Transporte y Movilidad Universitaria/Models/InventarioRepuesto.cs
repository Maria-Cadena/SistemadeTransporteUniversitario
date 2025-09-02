using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class InventarioRepuesto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El ID del repuesto es obligatorio.")]
        public int IdRepuesto { get; set; }

        [ForeignKey(nameof(IdRepuesto))]
        [JsonIgnore]
        public Repuesto? Repuesto { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(0, int.MaxValue, ErrorMessage = "La cantidad debe ser un número no negativo.")]
        public int Cantidad { get; set; }
        public bool IsDeleted { get; set; } = false; 
        public string Estado { get; set; } = "disponible";
    }
}
