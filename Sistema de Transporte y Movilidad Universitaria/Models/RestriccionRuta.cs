using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class RestriccionRuta
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "La ruta es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID de ruta debe ser un número positivo.")]
        public int IdRuta { get; set; }
        [ForeignKey(nameof(IdRuta))]
        [JsonIgnore]
        public Ruta? Ruta { get; set; }

        [Required(ErrorMessage = "El tipo de restricción es obligatorio.")]
        [StringLength(30)]
        [RegularExpression("^(peso|altura|cierre_temporal)$", ErrorMessage = "Tipo de restricción inválido (peso, altura o cierre_temporal).")]
        public string TipoRestriccion { get; set; }

        [StringLength(1000, ErrorMessage = "La descripción no debe exceder los 1000 caracteres.")]
        public string? Descripcion { get; set; }

        [DataType(DataType.DateTime, ErrorMessage = "Fecha de inicio inválida.")]
        public DateTime? FechaInicio { get; set; }

        [DataType(DataType.DateTime, ErrorMessage = "Fecha de fin inválida.")]
        public DateTime? FechaFin { get; set; }
    }
}
