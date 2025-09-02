using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Contrato
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El ID del usuario es obligatorio.")]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        [Required(ErrorMessage = "El tipo de contrato es obligatorio.")]
        public int IdTipoContrato { get; set; }
        [ForeignKey(nameof(IdTipoContrato))]
        [JsonIgnore]
        public TipoContrato? TipoContrato { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }

        [Required(ErrorMessage = "El estado del contrato es obligatorio.")]
        public int IdEstadoContrato { get; set; }
        [ForeignKey(nameof(IdEstadoContrato))]
        [JsonIgnore]
        public EstadoContrato? EstadoContrato { get; set; }

        [Required(ErrorMessage = "El salario base es obligatorio.")]
        [Range(0.01, 99999999.99, ErrorMessage = "El salario debe ser mayor que 0.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal SalarioBase { get; set; }

        public int? IdDepartamentoRh { get; set; }
        [ForeignKey(nameof(IdDepartamentoRh))]
        [JsonIgnore]
        public DepartamentoRH? DepartamentoRH { get; set; }
    }
}
