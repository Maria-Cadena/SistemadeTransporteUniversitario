using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class PuntoInteres
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del punto de interés es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; }

        [Range(-90, 90, ErrorMessage = "La latitud debe estar entre -90 y 90 grados.")]
        public decimal? Latitud { get; set; }

        [Range(-180, 180, ErrorMessage = "La longitud debe estar entre -180 y 180 grados.")]
        public decimal? Longitud { get; set; }

        public int? IdCampus { get; set; }

        [ForeignKey(nameof(IdCampus))]
        [JsonIgnore]
        public Campus? Campus { get; set; }

    }
}
