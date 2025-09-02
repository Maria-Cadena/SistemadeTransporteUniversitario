using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Descuento
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El código del descuento es obligatorio.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "El código debe tener entre 3 y 20 caracteres.")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El tipo de descuento es obligatorio.")]
        public int IdTipoDescuento { get; set; }
        [ForeignKey(nameof(IdTipoDescuento))]
        [JsonIgnore]
        public TipoDescuento? TipoDescuento { get; private set; }

        [Required(ErrorMessage = "El valor del descuento es obligatorio.")]
        [Range(0.01, 999.99, ErrorMessage = "El valor debe estar entre 0.01 y 999.99.")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Valor { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaInicio { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }
    }
}
