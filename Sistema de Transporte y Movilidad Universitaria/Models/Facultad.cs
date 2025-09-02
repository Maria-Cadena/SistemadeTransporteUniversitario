using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Facultad
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre de la facultad es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe especificarse el campus asociado.")]
        public int IdCampus { get; set; }

        [ForeignKey(nameof(IdCampus))]
        [JsonIgnore]
        public Campus? Campus { get; set; }
        public bool IsDeleted { get; set; } = false;

    }
}
