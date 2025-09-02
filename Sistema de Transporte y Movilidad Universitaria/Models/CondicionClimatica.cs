using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class CondicionClimatica
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La descripción del clima es obligatoria.")]
        [StringLength(100, ErrorMessage = "La descripción del clima no debe superar los 100 caracteres.")]
        public string DescripcionClima { get; set; }
    }
}
