using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class ModeloVehiculo
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del modelo es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no debe superar los 100 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El fabricante es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID de fabricante debe ser positivo.")]
        public int IdFabricante { get; set; }

        [ForeignKey(nameof(IdFabricante))]
        [JsonIgnore]
        public FabricanteVehiculo? Fabricante { get; set; }
    }
}
