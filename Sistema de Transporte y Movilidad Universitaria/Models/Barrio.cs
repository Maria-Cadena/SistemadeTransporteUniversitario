using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Barrio
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del barrio es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]

        public string Nombre { get; set; }
        public bool IsDeleted { get; set; } = false;

        [Required(ErrorMessage = "Debe especificarse un municipio asociado.")]
        public int IdMunicipio { get; set; }

        [ForeignKey(nameof(IdMunicipio))]
        [JsonIgnore]
        public Municipio? Municipio { get; set; }
    }
}
