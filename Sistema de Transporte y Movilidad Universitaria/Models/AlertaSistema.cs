using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class AlertaSistema
    {
        [Key]
        public long Id { get; set; }

        public Guid? IdViaje { get; set; }
        [ForeignKey(nameof(IdViaje))]
        [JsonIgnore]
        public Viaje? Viaje { get; set; }

        [Required]
        [StringLength(255, MinimumLength = 5, ErrorMessage = "El mensaje debe tener entre 5 y 255 caracteres.")]
        public string Mensaje { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [RegularExpression("^(informativa|advertencia|critica)$", ErrorMessage = "Tipo de alerta inválido.")]
        public string Tipo { get; set; } = "informativa";

        [DataType(DataType.DateTime)]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public bool EsLeida { get; set; } = false;
    }
}
