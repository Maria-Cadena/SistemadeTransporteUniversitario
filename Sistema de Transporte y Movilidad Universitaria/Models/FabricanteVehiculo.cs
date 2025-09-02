using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class FabricanteVehiculo
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del fabricante es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no debe superar los 100 caracteres.")]
        public string Nombre { get; set; }
    }
}
