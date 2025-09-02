using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class PersonaSEGIP
    {
        [Key]
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Debe especificarse un tipo de identificación.")]
        public int IdTipoIdentificacion { get; set; }
        [ForeignKey(nameof(IdTipoIdentificacion))]
        [JsonIgnore]
        public TipoIdentificacion? TipoIdentificacion { get; set; }

        [Required(ErrorMessage = "El número de identificación es obligatorio.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El número de identificación debe tener entre 3 y 50 caracteres.")]
        public string NumeroIdentificacion { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "El nombre completo debe tener entre 5 y 200 caracteres.")]
        [RegularExpression(@"^[a-zA-ZÁÉÍÓÚáéíóúñÑ\s'-]+$", ErrorMessage = "El nombre completo solo puede contener letras y espacios.")]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El apellido completo es obligatorio.")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "El apellido completo debe tener entre 5 y 200 caracteres.")]
        [RegularExpression(@"^[a-zA-ZÁÉÍÓÚáéíóúñÑ\s'-]+$", ErrorMessage = "El apellido completo solo puede contener letras y espacios.")]
        public string Apellido { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaNacimiento { get; set; }

        public int? LugarNacimiento { get; set; }
        [ForeignKey(nameof(LugarNacimiento))]
        [JsonIgnore]
        public Municipio? Municipio { get; set; }
        [Required(ErrorMessage = "El género es obligatorio.")]
        [RegularExpression(@"^(Masculino|Femenino|Otro)$", ErrorMessage = "El género debe ser 'Masculino', 'Femenino' u 'Otro'.")]
        public string Genero { get; set; }
        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(300, MinimumLength = 5, ErrorMessage = "La dirección debe tener entre 5 y 300 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9ÁÉÍÓÚáéíóúñÑ#\.\,\-°º\s]+$", ErrorMessage = "La dirección contiene caracteres inválidos.")]
        public string Direccion { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
