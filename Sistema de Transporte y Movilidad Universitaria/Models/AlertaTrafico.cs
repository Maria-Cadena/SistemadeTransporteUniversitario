using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class AlertaTrafico
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El evento relacionado es obligatorio.")]
        [Range(1, long.MaxValue, ErrorMessage = "ID de evento inválido.")]
        public long IdEvento { get; set; }
        [ForeignKey(nameof(IdEvento))]
        [JsonIgnore]
        public EventoTrafico? EventoTrafico { get; set; }

        [Required(ErrorMessage = "El mensaje de la alerta es obligatorio.")]
        [StringLength(255, ErrorMessage = "El mensaje no debe superar los 255 caracteres.")]
        public string Mensaje { get; set; }

        [Required(ErrorMessage = "El tipo de alerta es obligatorio.")]
        [StringLength(20)]
        [RegularExpression("^(informativa|advertencia|critica)$", ErrorMessage = "Tipo de alerta inválido (informativa, advertencia o critica).")]
        public string Tipo { get; set; }
    }
}
