using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Tarifa
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la tarifa es obligatorio.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 50 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es obligatorio.")]
        [Range(0.01, 9999999.99, ErrorMessage = "El monto debe ser mayor que 0.")]
        public decimal Monto { get; set; }

        public int? IdZona { get; set; }
        [ForeignKey(nameof(IdZona))]
        [JsonIgnore]
        public ZonaTarifaria? ZonaTarifaria { get; set; }
        public bool IsDeleted { get; set; } = false;

    }
}
