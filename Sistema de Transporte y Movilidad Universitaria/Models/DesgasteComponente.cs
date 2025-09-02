using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class DesgasteComponente
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public int IdVehiculo { get; set; }

        [ForeignKey(nameof(IdVehiculo))]
        [JsonIgnore]
        public Vehiculo? Vehiculo { get; set; }

        [Required(ErrorMessage = "El nombre del componente es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre del componente debe tener entre 2 y 100 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El kilometraje de desgaste es obligatorio.")]
        [Range(0.01, 1000000, ErrorMessage = "El kilometraje debe ser mayor que cero.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal KilometrajeDesgaste { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
