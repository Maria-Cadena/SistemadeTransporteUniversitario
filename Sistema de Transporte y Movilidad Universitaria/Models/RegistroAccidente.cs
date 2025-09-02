using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class RegistroAccidente
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public int IdVehiculo { get; set; }
        [ForeignKey(nameof(IdVehiculo))]
        public Vehiculo? Vehiculo { get; set; }
        [JsonIgnore]
        public long? IdConductor { get; set; }
        [ForeignKey(nameof(IdConductor))]
        [JsonIgnore]
        public Conductor? Conductor { get; set; }

        [Required(ErrorMessage = "La fecha del accidente es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaAccidente { get; set; }

        [StringLength(2000, ErrorMessage = "La descripción no debe superar 2000 caracteres.")]
        public string? Descripcion { get; set; }


    }
}
