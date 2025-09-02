using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class RolPermiso
    {
        [Key]
        public int Id { get; set; }
        public int IdRol { get; set; }
        [ForeignKey(nameof(IdRol))]
        [JsonIgnore]
        public Rol? Rol { get; set; }
        public int IdPermiso { get; set; }
        [ForeignKey(nameof(IdPermiso))]
        [JsonIgnore]
        public Permiso? Permiso { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
