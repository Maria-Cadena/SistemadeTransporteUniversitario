using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class PoliticaCancelacion
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre de la política es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "La descripción no puede superar los 1000 caracteres.")]
        public string? Descripcion { get; set; }

        [Range(0, 100, ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal? PorcentajeReembolso { get; set; }
    }
}
