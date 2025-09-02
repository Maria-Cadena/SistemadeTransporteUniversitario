using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class SuscripcionRuta
    {
        [Key]
        public long Id{ get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio.")]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        [Required(ErrorMessage = "La ruta es obligatoria.")]
        public int IdRuta { get; set; }
        [ForeignKey(nameof (IdRuta))]
        [JsonIgnore]
        public Ruta? Ruta { get;set; }
    }
}
