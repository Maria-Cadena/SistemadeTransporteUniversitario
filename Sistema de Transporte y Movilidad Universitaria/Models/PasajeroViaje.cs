using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class PasajeroViaje
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El ID del viaje es obligatorio.")]
        public Guid IdViaje { get; set; }
        [ForeignKey(nameof(IdViaje))]
        [JsonIgnore]
        public Viaje? Viaje { get; set; }

        [Required(ErrorMessage = "El ID del usuario es obligatorio.")]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof (IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        public int? IdTipoPasajero { get; set; }
        [ForeignKey(nameof(IdTipoPasajero))]
        [JsonIgnore]
        public TipoPasajero? TipoPasajero { get; set; }

        [Required(ErrorMessage = "La parada de abordaje es obligatoria.")]
        public int IdParadaAbordaje { get; set; }

        [ForeignKey(nameof(IdParadaAbordaje))]
        [JsonIgnore]
        public Parada? ParadaAbordaje { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El punto de descenso debe ser mayor a 0.")]
        public int? IdPuntoDescenso { get; set; }

        [ForeignKey(nameof(IdPuntoDescenso))]
        [JsonIgnore]
        public Parada? PuntoDescenso { get; set; }
        public DateTime? FechaAbordaje { get; set; }
        public DateTime? FechaDesenco { get; set; }

    }
}
