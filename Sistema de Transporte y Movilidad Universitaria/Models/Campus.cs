using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Campus
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del campus es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre del campus debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El Id de la universidad es obligatorio.")]
        public int IdUniversidad { get; set; }

        [ForeignKey(nameof(IdUniversidad))]
        [JsonIgnore]
        public Universidad? Universidad { get; set; }

        public int? IdTipoCampus { get; set; }

        [ForeignKey(nameof(IdTipoCampus))]
        [JsonIgnore]
        public TipoCampus? TipoCampus { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
