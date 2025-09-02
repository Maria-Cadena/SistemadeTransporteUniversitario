using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Conductor
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID de usuario es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "ID de usuario inválido.")]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]

        [JsonIgnore]
        public Usuario? Usuario { get; set; }
        [Required(ErrorMessage = "La licencia es obligatoria.")]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "La licencia debe tener entre 5 y 50 caracteres.")]
        public string Licencia { get; set; }

        [DataType(DataType.Date, ErrorMessage = "La fecha de vencimiento debe ser válida.")]
        public DateTime? FechaVencimientoLicencia { get; set; }

        public int? IdEmpresa { get; set; }

        [ForeignKey(nameof(IdEmpresa))]
        [JsonIgnore]
        public EmpresaTransporte? Empresa { get; set; }
        public bool Estado { get; set; }
    }
}
