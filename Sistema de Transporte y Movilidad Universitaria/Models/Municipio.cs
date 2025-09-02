using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.Threading;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Municipio
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del municipio es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]

        public string Nombre { get; set; }
        public bool IsDeleted { get; set; } = false;
        [Required(ErrorMessage = "Debe especificarse una provincia asociada.")]

        public int IdProvincia { get; set; }
        [ForeignKey(nameof(IdProvincia))]
        [JsonIgnore]
        public Provincia? Provincia { get; set; }
    }
}
