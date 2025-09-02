using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class UsuarioTipo
    {
        [Key]
        public int Id { get; set; }
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }
        public bool IsDeleted { get; set; } = false;
        public int IdTipoUsuario { get; set; }
        [ForeignKey(nameof(IdTipoUsuario))]
        [JsonIgnore]
        public TipoUsuario? TipoUsuario { get; set; }
    }
}
