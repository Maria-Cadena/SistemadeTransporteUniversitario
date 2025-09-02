using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class ContactoPersona
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid IdPersona { get; set; }
        [ForeignKey(nameof(IdPersona))]
        [JsonIgnore]
        public PersonaSEGIP? Persona { get; set; }

        [Required]
        public int IdTipoContacto { get; set; }
        [ForeignKey(nameof(IdTipoContacto))]
        [JsonIgnore]
        public TipoContacto? Contacto { get; set; }
        [Required, StringLength(255)]
        public string Valor { get; set; }

        public bool EsVerificado { get; set; } = false;
        public bool IsDeleted { get; set; } = false;

    }
}
