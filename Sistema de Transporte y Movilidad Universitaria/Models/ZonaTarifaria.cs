using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class ZonaTarifaria
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la zona es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre de la zona no debe exceder los 100 caracteres.")]
        public string Nombre { get; set; }

        [StringLength(1000, ErrorMessage = "La descripción no debe exceder los 1000 caracteres.")]
        public string Descripcion { get; set; }
        public bool IsDeleted { get; set; } = false;

    }
}
