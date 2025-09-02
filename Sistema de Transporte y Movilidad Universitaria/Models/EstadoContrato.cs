using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class EstadoContrato
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del estado de contrato es obligatorio.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 50 caracteres.")]
        public string Nombre { get; set; } = string.Empty;
        public bool EsActiva { get; set; } = true;
    }
}
