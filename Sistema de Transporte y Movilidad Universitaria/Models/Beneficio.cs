using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Beneficio
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del beneficio es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; }

        [StringLength(2000, ErrorMessage = "La descripción no debe exceder los 2000 caracteres.")]
        public string? Descripcion { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
