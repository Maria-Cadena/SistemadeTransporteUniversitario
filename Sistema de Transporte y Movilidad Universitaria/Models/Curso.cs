using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Curso
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del curso es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre del curso debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El código del curso es obligatorio.")]
        [StringLength(20, ErrorMessage = "El código del curso no debe exceder los 20 caracteres.")]
        public string Codigo { get; set; }

        [Required(ErrorMessage = "El Id de la carrera es obligatorio.")]
        public int IdCarrera { get; set; }
        [ForeignKey(nameof(IdCarrera))]
        [JsonIgnore]
        public Carrera? Carrera { get; set; }
    }
}
