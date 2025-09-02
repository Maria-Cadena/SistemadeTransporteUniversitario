using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Pais
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del país es obligatorio")]
        [StringLength(100, MinimumLength = 3)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El código ISO es obligatorio")]
        [StringLength(3, MinimumLength = 2)]
        [RegularExpression("^[A-Z]{2,3}$", ErrorMessage = "El código ISO debe ser de 2 a 3 letras en mayúsculas")]
        public string CodigoIso { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
