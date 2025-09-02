using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Models
{
    public class DocumentoEmpleado
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "El ID del usuario es obligatorio.")]
        public Guid IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
        public int IdTipoDocumento { get; set; }
        [ForeignKey(nameof(IdTipoDocumento))]
        [JsonIgnore]
        public TipoDocumentoRH? TipoDocumentoRH { get; set; }

        [Required(ErrorMessage = "La URL del documento es obligatoria.")]
        [StringLength(255, ErrorMessage = "La URL no debe superar los 255 caracteres.")]
        public string UrlDocumento { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "El nombre del archivo no debe superar los 100 caracteres.")]
        public string? NombreArchivo { get; set; }

        [StringLength(10, ErrorMessage = "La extensión no debe superar los 10 caracteres.")]
        public string? Extension { get; set; }

        public long? TamanoBytes { get; set; }

        public DateTime FechaSubida { get; set; } = DateTime.Now;
    }
}
