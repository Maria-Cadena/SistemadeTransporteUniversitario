using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class HorarioRecurrente
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La ruta es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La ruta debe ser un valor válido.")]
        public int IdRuta { get; set; }

        [ForeignKey(nameof(IdRuta))]
        [JsonIgnore]
        public Ruta? Ruta { get; set; }


        [Required(ErrorMessage = "La hora de salida es obligatoria.")]
        [DataType(DataType.Time)]
        public TimeSpan HoraSalida { get; set; }

        [Required(ErrorMessage = "Debe indicar al menos un día.")]
        [StringLength(100, ErrorMessage = "Los días de la semana no deben exceder los 100 caracteres.")]
        [RegularExpression(@"^(Lunes|Martes|Miércoles|Jueves|Viernes|Sábado|Domingo)(,(Lunes|Martes|Miércoles|Jueves|Viernes|Sábado|Domingo))*$",
            ErrorMessage = "Formato de días inválido. Use días separados por comas sin espacios.")]
        public string DiasSemana { get; set; } // Ejemplo: "Lunes,Miércoles,Viernes"
    }
}
