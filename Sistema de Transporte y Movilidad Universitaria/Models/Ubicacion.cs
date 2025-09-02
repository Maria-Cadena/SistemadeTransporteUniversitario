using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Ubicacion
    {
        [Key]
        public long Id { get; set; }

        [StringLength(200, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 200 caracteres.")]

        public string Nombre { get; set; }

        [Required(ErrorMessage = "La latitud es obligatoria.")]
        [Range(-90, 90, ErrorMessage = "La latitud debe estar entre -90 y 90.")]

        public decimal Latitud { get; set; }

        [Required(ErrorMessage = "La longitud es obligatoria.")]
        [Range(-180, 180, ErrorMessage = "La longitud debe estar entre -180 y 180.")]

        public decimal Longitud { get; set; }
        public bool IsDeleted { get; set; } = false;

        public long? IdCalle { get; set; }
        [ForeignKey(nameof(IdCalle))]
        [JsonIgnore]
        public Calle? Calle { get; set; }
        public int? IdBarrio { get; set; }
        [ForeignKey(nameof(IdBarrio))]
        [JsonIgnore]
        public Barrio? Barrio { get; set; }
        public int? IdTipoUbicacion { get; set; }
        [ForeignKey(nameof(IdTipoUbicacion))]
        [JsonIgnore]
        public TipoUbicacion? TipoUbicacion { get; set; }
    }
}
