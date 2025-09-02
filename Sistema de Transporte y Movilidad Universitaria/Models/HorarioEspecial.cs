using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class HorarioEspecial
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El ID de la ruta es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID de ruta debe ser un número positivo.")]
        public int IdRuta { get; set; }
        [ForeignKey(nameof(IdRuta))]
        [JsonIgnore]
        public Ruta? Ruta { get; set; }

        [Required(ErrorMessage = "La fecha especial es obligatoria.")]
        [DataType(DataType.Date, ErrorMessage = "La fecha especial debe tener un formato de fecha válido.")]
        public DateTime FechaEspecial { get; set; }

        [Required(ErrorMessage = "La hora de salida es obligatoria.")]
        [DataType(DataType.Time, ErrorMessage = "La hora de salida debe tener un formato de hora válido.")]
        public TimeSpan HoraSalida { get; set; }

        [StringLength(255, ErrorMessage = "La descripción no debe superar los 255 caracteres.")]
        public string? Descripcion { get; set; }
    }
}
