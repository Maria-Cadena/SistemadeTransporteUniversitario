using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Perfil
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        [Url(ErrorMessage = "Debe ser una URL válida")]
        public string UrlFotoPerfil { get; set; }
        [StringLength(2000, ErrorMessage = "La biografía no debe exceder los 2000 caracteres.")]
        public string Biografia { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
