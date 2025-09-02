using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Vehiculo
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El modelo es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "ID de modelo inválido.")]
        public int IdModelo { get; set; }

        [ForeignKey(nameof(IdModelo))]
        [JsonIgnore]
        public ModeloVehiculo? Modelo { get; set; }

        [Required(ErrorMessage = "La placa es obligatoria.")]
        [StringLength(20, ErrorMessage = "La placa no debe superar los 20 caracteres.")]
        public string Placa { get; set; }

        [StringLength(20)]
        [RegularExpression("^(disponible|en_uso|mantenimiento)?$", ErrorMessage = "Estado inválido.")]
        public string Estado { get; set; } = "disponible";

        [Range(0, 9999999.99, ErrorMessage = "El kilometraje debe ser un número positivo.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? Kilometraje { get; set; }

        [Range(1900, 2100, ErrorMessage = "El año debe estar entre 1900 y 2100.")]
        public int? Año { get; set; }
        [Range(1900, 2100, ErrorMessage = "El año debe estar entre 1900 y 2100.")]
        public int? CapacidadPasajeros { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ID de tipo de vehículo inválido.")]
        public int? IdTipoVehiculo { get; set; }

        [ForeignKey(nameof(IdTipoVehiculo))]
        [JsonIgnore]
        public TipoVehiculo? TipoVehiculo { get; set; }
        public int? IdEmpresa { get; set; }

        [ForeignKey(nameof(IdEmpresa))]
        [JsonIgnore]
        public EmpresaTransporte? Empresa { get; set; }
    }
}
