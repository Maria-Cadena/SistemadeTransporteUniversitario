using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Universidad
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la universidad es obligatorio")]
        [StringLength(200, MinimumLength = 3)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "El acrónimo no puede exceder 20 caracteres")]
        public string? Acronimo { get; set; }

        [Required(ErrorMessage = "El dominio de correo es obligatorio")]
        [StringLength(100, ErrorMessage = "El dominio de correo no puede exceder 100 caracteres")]
        public string DominioCorreo { get; set; } = string.Empty;
        public bool EsVerificado { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
    }
}
