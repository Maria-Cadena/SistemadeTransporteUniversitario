using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class EmpresaTransporte
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la empresa es obligatorio.")]
        [StringLength(200, ErrorMessage = "El nombre no debe superar los 200 caracteres.")]
        public string Nombre { get; set; }

        [StringLength(100, ErrorMessage = "El nombre del contacto no debe superar los 100 caracteres.")]
        public string? ContactoPrincipal { get; set; }

        [EmailAddress(ErrorMessage = "Correo electrónico inválido.")]
        [StringLength(100)]
        public string? EmailContacto { get; set; }

        [Phone(ErrorMessage = "Número de teléfono inválido.")]
        [StringLength(50)]
        public string? TelefonoContacto { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaContrato { get; set; }

        public bool EsActiva { get; set; } = true;
        [StringLength(500, ErrorMessage = "La URL del logo no debe superar los 500 caracteres.")]
        public string? UrlLogo { get; set; }
    }
}
