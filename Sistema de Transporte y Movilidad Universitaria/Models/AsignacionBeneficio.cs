using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class AsignacionBeneficio
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El contrato es obligatorio.")]
        public Guid IdContrato { get; set; }
        [ForeignKey(nameof(IdContrato))]
        [JsonIgnore]
        public Contrato? Contrato { get; set; }

        [Required(ErrorMessage = "El beneficio es obligatorio.")]
        public int IdBeneficio { get; set; }
        [ForeignKey(nameof(IdBeneficio))]
        [JsonIgnore]
        public Beneficio? Beneficio { get; set; }

        [Required(ErrorMessage = "La fecha de asignación es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaAsignacion { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime? FechaEliminacion { get; set; }
    }
}
