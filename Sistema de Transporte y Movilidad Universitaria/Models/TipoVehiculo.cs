using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class TipoVehiculo
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del tipo de vehículo es obligatorio.")]
        [StringLength(50, ErrorMessage = "El nombre no debe superar los 50 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La capacidad máxima es obligatoria.")]
        [Range(1, 500, ErrorMessage = "La capacidad máxima debe ser un valor positivo.")]
        public int CapacidadMaxima { get; set; }
    }
}
