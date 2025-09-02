using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class TareaMantenimiento
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la tarea es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; }

        [StringLength(1000, ErrorMessage = "La descripción no debe superar los 1000 caracteres.")]
        public string? Descripcion { get; set; }
    }
}
