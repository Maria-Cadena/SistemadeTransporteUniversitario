using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class DocumentoVehiculo
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public int IdVehiculo { get; set; }

        [ForeignKey(nameof(IdVehiculo))]
        [JsonIgnore]
        public Vehiculo? Vehiculo { get; set; }

        [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El tipo de documento debe tener entre 3 y 100 caracteres.")]
        public string TipoDocumento { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaExpiracion { get; set; }
    }
}
