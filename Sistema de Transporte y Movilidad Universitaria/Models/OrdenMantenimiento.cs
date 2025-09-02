using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class OrdenMantenimiento
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID del vehículo es obligatorio.")]
        public int IdVehiculo { get; set; }

        [ForeignKey(nameof(IdVehiculo))]
        [JsonIgnore]
        public Vehiculo? Vehiculo { get; set; }

        [Required(ErrorMessage = "El tipo de mantenimiento es obligatorio.")]
        public int IdTipoMantenimiento { get; set; }

        [ForeignKey(nameof(IdTipoMantenimiento))]
        [JsonIgnore]
        public TipoMantenimiento? TipoMantenimiento { get; set; }

        public int? IdProveedor { get; set; }

        [ForeignKey(nameof(IdProveedor))]
        [JsonIgnore]
        public ProveedorMantenimiento? Proveedor { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }

        [Range(0, 9999999.99, ErrorMessage = "El costo debe ser un número positivo.")]
        public decimal? Costo { get; set; }

        [StringLength(1000, ErrorMessage = "La descripción no debe superar los 1000 caracteres.")]
        public string? Descripcion { get; set; }
    }
}
