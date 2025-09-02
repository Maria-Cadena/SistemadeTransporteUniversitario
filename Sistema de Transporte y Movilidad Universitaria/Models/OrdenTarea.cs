using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class OrdenTarea
    {
        [Key]
        public long Id { get; set; }
        [Required]
        public long IdOrden { get; set; }
        [ForeignKey(nameof(IdOrden))]
        [JsonIgnore]
        public OrdenMantenimiento? Orden { get; set; }

        [Required]
        public int IdTarea { get; set; }
        [ForeignKey(nameof(IdTarea))]
        [JsonIgnore]
        public TareaMantenimiento? Tarea { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio.")]
        [StringLength(20)]
        [RegularExpression("^(pendiente|en_progreso|completada)$", ErrorMessage = "Estado inválido. Use: pendiente, en_progreso o completada.")]
        public string Estado { get; set; } = "pendiente";
    }
}
