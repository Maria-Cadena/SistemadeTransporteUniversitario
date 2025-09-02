using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class UsuarioRol
    {
        [Key]
        public int Id { get; set; }
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }
        public int IdRol { get; set; }

        [ForeignKey(nameof(IdRol))]
        [JsonIgnore]
        public Rol? Rol { get; set; }
    }
}
