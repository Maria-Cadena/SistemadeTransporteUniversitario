using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class ZonaGeografica
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre de la zona geográfica es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "La descripción no debe exceder los 1000 caracteres.")]
        public string? Descripcion { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
