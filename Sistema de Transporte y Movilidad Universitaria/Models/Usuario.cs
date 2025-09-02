using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Usuario
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? IdPersona { get; set; }
        [ForeignKey(nameof(IdPersona))]
        [JsonIgnore]
        public PersonaSEGIP? Persona { get; set; }
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato de email invalido")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "El correo debe tener entre 5 y 100 caracteres.")]
        public string Email { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public bool EsActivo { get; set; } = true;
        public int Telefono { get; set; }

        public Autenticacion? Autenticacion { get; set; }
        public Perfil? Perfil { get; set; }
        public List<SesionUsuario> Sesiones { get; set; } = new List<SesionUsuario>();
        public List<UsuarioTipo> UsuarioTipos { get; set; } = new List<UsuarioTipo>();
        public List<UsuarioRol> UsuarioRoles { get; set; } = new List<UsuarioRol>();
    }
}
