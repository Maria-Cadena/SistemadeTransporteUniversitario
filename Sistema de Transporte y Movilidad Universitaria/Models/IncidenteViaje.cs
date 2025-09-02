using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class IncidenteViaje
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID del viaje es obligatorio.")]

        public Guid IdViaje { get; set; }
        [ForeignKey(nameof(IdViaje))]
        [JsonIgnore]
        public Viaje? Viaje { get; set; }
        public int? IdTipoIncidente { get; set; }
        [ForeignKey(nameof(IdTipoIncidente))]
        [JsonIgnore]
        public TipoIncidente? TipoIncidente { get; set; }

        [StringLength(1000, ErrorMessage = "La descripción no debe exceder los 1000 caracteres.")]
        public string? Descripcion { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
