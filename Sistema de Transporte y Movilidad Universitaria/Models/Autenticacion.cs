using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Autenticacion
    {

        [Key]
        public Guid Id { get; set; }
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }
        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(255, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 255 caracteres.")]
        [DataType(DataType.Password)]
        public string ContrasenaHash { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? UltimoAcceso { get; set; }

        [Range(0, 10, ErrorMessage = "El número de intentos fallidos debe estar entre 0 y 10")]
        public int IntentosFallidos { get; set; } = 0;

        [DataType(DataType.DateTime)]
        public DateTime? FechaBloqueo { get; set; }

        //// Validación lógica sugerida (para usar en la lógica del servicio, no directamente en la entidad)
        //public bool EstaBloqueado => FechaBloqueo.HasValue && FechaBloqueo.Value > DateTime.UtcNow;
    }
}
