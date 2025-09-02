using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Docente
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El Id del usuario es obligatorio.")]
        public Guid IdUsuario { get; set; }

        [ForeignKey(nameof(IdUsuario))]

        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        [Required(ErrorMessage = "El número de empleado es obligatorio.")]
        [StringLength(50, ErrorMessage = "El número de empleado no debe exceder los 50 caracteres.")]
        public string NumeroEmpleado { get; set; }
    }
}
