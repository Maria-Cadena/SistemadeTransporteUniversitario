using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class HistorialSalarial
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El contrato es obligatorio.")]
        public Guid IdContrato { get; set; }
        [ForeignKey(nameof(IdContrato))]
        [JsonIgnore]
        public Contrato? Contrato { get; set; }

        [Required(ErrorMessage = "El salario anterior es obligatorio.")]
        [Range(0.01, 99999999.99)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal SalarioAnterior { get; set; }

        [Required(ErrorMessage = "El salario nuevo es obligatorio.")]
        [Range(0.01, 99999999.99)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal SalarioNuevo { get; set; }

        [Required(ErrorMessage = "La fecha del cambio es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaCambio { get; set; }

        [StringLength(255, ErrorMessage = "El motivo no puede exceder los 255 caracteres.")]
        public string? Motivo { get; set; }
    }
}
