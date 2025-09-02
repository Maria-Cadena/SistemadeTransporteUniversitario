using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class MetodoPagoUsuario
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio.")]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        [Required(ErrorMessage = "El método de pago es obligatorio.")]
        public Guid IdMetodoPago { get; set; }
        [ForeignKey(nameof (IdMetodoPago))]
        [JsonIgnore]
        public MetodoPago? MetodoPago { get; set; }

        [StringLength(255, ErrorMessage = "El token de pago no puede exceder los 255 caracteres.")]
        public string? TokenPago { get; set; }
    }
}
