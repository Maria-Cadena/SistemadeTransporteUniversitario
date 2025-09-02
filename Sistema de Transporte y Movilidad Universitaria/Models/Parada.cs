using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Parada
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la parada es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre de la parada no debe exceder los 100 caracteres.")]
        public string Nombre { get; set; }

        [Range(-90, 90, ErrorMessage = "La latitud debe estar entre -90 y 90 grados.")]
        public decimal? Latitud { get; set; }

        [Range(-180, 180, ErrorMessage = "La longitud debe estar entre -180 y 180 grados.")]
        public decimal? Longitud { get; set; }

        public int? IdTipoParada { get; set; }

        [ForeignKey(nameof(IdTipoParada))]

        [JsonIgnore]
        public TipoParada? TipoParada { get; set; }

    }
}
