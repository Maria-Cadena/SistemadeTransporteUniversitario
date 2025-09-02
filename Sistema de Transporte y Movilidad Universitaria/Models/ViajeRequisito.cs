using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class ViajeRequisito
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El ID del viaje es obligatorio.")]
        public Guid IdViaje { get; set; }
        [ForeignKey(nameof(IdViaje))]
        [JsonIgnore]
        public Viaje? Viaje { get; set; }
        [Required(ErrorMessage = "El ID del requisito es obligatorio.")]
        public int IdRequisito { get; set; }
        [ForeignKey(nameof (IdRequisito))]
        [JsonIgnore]
        public RequisitoViaje? RequisitoViaje { get; set; }

        public bool EstadoCumplimiento { get; set; }

    }
}
