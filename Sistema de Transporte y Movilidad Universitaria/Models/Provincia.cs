using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Provincia
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la provincia es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
        [RegularExpression(@"^[a-zA-ZÁÉÍÓÚáéíóúñÑ\s'-]+$", ErrorMessage = "El nombre solo puede contener letras y espacios.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Debe especificarse una ciudad asociada.")]
        [ForeignKey(nameof(Ciudad))]
        public int IdCiudad { get; set; }
        [ForeignKey(nameof(IdCiudad))]
        [JsonIgnore]
        public Ciudad? Ciudad { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
