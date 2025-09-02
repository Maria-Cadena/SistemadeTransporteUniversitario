using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class RutaParada
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdRuta { get; set; }
        [ForeignKey(nameof(IdRuta))]
        [JsonIgnore]
        public Ruta? Ruta { get; set; }

        [Required]
        public int IdParada { get; set; }
        [ForeignKey(nameof(IdParada))]
        [JsonIgnore]
        public Parada? Parada { get; set; }

        [Required(ErrorMessage = "El orden es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El orden debe ser mayor que cero.")]
        public int Orden { get; set; }

        [Range(0, 9999, ErrorMessage = "El tiempo promedio debe ser un valor positivo en minutos.")]
        public int? TiempoPromedioLlegada { get; set; }


    }
}
