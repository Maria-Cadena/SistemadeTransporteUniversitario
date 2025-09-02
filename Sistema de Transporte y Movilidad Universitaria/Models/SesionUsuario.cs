using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class SesionUsuario
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El Id del usuario es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El Id de usuario debe ser mayor a 0.")]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario Usuario { get; set; }

        [Required(ErrorMessage = "El token de sesión es obligatorio.")]
        [StringLength(255, ErrorMessage = "El token de sesión no debe exceder los 255 caracteres.")]
        public string TokenSesion { get; set; }

        [StringLength(50, ErrorMessage = "La dirección IP no debe exceder los 50 caracteres.")]
        [RegularExpression(@"^([0-9]{1,3}\.){3}[0-9]{1,3}$", ErrorMessage = "La IP no tiene un formato válido.")]
        public string IpDireccion { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime FechaInicio { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? FechaFin { get; set; }
    }
}
