using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Estudiante
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El Id del usuario es obligatorio.")]
        public Guid IdUsuario { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        [Required(ErrorMessage = "La matrícula es obligatoria.")]
        [StringLength(50, ErrorMessage = "La matrícula no debe exceder los 50 caracteres.")]
        public string Matricula { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaIngreso { get; set; }
    }
}
