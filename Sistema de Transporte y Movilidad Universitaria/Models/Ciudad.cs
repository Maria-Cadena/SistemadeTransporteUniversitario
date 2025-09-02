using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Ciudad
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la ciudad es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre de la ciudad debe tener entre 2 y 100 caracteres.")]
        [RegularExpression(@"^[a-zA-ZÁÉÍÓÚáéíóúñÑ\s'-]+$", ErrorMessage = "El nombre de la ciudad solo puede contener letras y espacios.")]

        public string Nombre { get; set; }

        [Required(ErrorMessage = "El país es obligatorio.")]
        public int IdPais { get; set; }
        [ForeignKey(nameof(IdPais))]
        [JsonIgnore]
        public Pais? Pais { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
