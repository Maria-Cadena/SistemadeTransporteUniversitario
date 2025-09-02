using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class HistorialPuntajePromedio
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El tipo de entidad es obligatorio.")]
        
        public int EntidadId { get; set; }
        [ForeignKey(nameof(EntidadId))]
        [JsonIgnore]
        public TipoResena? TipoResena { get; set; }

        [Required(ErrorMessage = "El puntaje promedio es obligatorio.")]
        [Range(0.00, 5.00, ErrorMessage = "El puntaje debe estar entre 0.00 y 5.00.")]
        [Column(TypeName = "decimal(3,2)")]
        public decimal PuntajePromedio { get; set; }

        [Required(ErrorMessage = "La fecha de cálculo es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaCalculo { get; set; }
    }
}
