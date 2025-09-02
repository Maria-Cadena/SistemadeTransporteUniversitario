using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class EventoParada
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID de la parada del viaje es obligatorio.")]
        public long IdParadaViaje { get; set; }
        [ForeignKey(nameof(IdParadaViaje))]
        [JsonIgnore]
        public ParadaRealizadaViaje? ParadaRealizadaViaje { get; set; }

        [Required]
        [StringLength(30)]
        [RegularExpression("^(llegada_temprana|retraso|omision)$", ErrorMessage = "Tipo de evento inválido.")]
        public string TipoEvento { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "La descripción no debe exceder los 1000 caracteres.")]
        public string? Descripcion { get; set; }
    }
}
