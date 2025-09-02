using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class RepuestoOrden
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "El ID de la orden es obligatorio.")]
        public long IdOrden { get; set; }
        [ForeignKey(nameof(IdOrden))]
        [JsonIgnore]
        public OrdenMantenimiento? OrdenMantenimiento { get; set; }
        [Required(ErrorMessage = "El ID del repuesto es obligatorio.")]
        public int IdRepuesto { get; set; }
        [ForeignKey(nameof(IdRepuesto))]
        [JsonIgnore]
        public Repuesto? Repuesto { get; set; }

        [Required(ErrorMessage = "La cantidad del repuesto es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
        public int Cantidad { get; set; }
    }
}
