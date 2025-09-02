using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class Ruta
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la ruta es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre de la ruta no debe exceder los 100 caracteres.")]
        public string Nombre { get; set; }

        [StringLength(1000, ErrorMessage = "La descripción no debe exceder los 1000 caracteres.")]
        public string Descripcion { get; set; }

        public int? IdZonaTarifa { get; set; }

        [ForeignKey(nameof(IdZonaTarifa))]
        [JsonIgnore]
        public ZonaTarifaria? ZonaTarifaria { get; set; }

        public bool EsActiva { get; set; } = true;
    }
}
