using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Data;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentoEmpleadoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public DocumentoEmpleadoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<ActionResult<IEnumerable<DocumentoEmpleado>>> GetDocumentosPorUsuario(Guid idUsuario)
        {
            var documentos = await context.DocumentoEmpleado
                .Where(de => de.IdUsuario == idUsuario)
                .Include(de => de.TipoDocumentoRH)
                .ToListAsync();

            if (!documentos.Any())
            {
                return NotFound($"No se encontraron documentos para el usuario con ID '{idUsuario}'.");
            }

            return Ok(documentos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DocumentoEmpleado>> GetDocumentoEmpleado(long id)
        {
            var documento = await context.DocumentoEmpleado
                .Include(de => de.TipoDocumentoRH)
                .FirstOrDefaultAsync(de => de.Id == id);

            if (documento == null)
            {
                return NotFound("Documento no encontrado.");
            }

            return Ok(documento);
        }

        [HttpPost]
        public async Task<ActionResult<DocumentoEmpleado>> PostDocumentoEmpleado([FromBody] DocumentoEmpleado documentoEmpleado)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await context.Usuario.AnyAsync(u => u.Id == documentoEmpleado.IdUsuario && u.EsActivo))
            {
                return BadRequest($"El usuario con ID '{documentoEmpleado.IdUsuario}' no existe o no esta activo.");
            }

            if (!await context.TipoDocumentoRH.AnyAsync(td => td.IdTipoDocumentoRh == documentoEmpleado.IdTipoDocumento && !td.IsDeleted))
            {
                return BadRequest($"El tipo de documento con ID '{documentoEmpleado.IdTipoDocumento}' no existe o ha sido eliminado.");
            }

            context.DocumentoEmpleado.Add(documentoEmpleado);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetDocumentoEmpleado", new { id = documentoEmpleado.Id }, documentoEmpleado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutDocumentoEmpleado(long id, [FromBody] DocumentoEmpleado documentoEmpleado)
        {
            if (id != documentoEmpleado.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var documentoToUpdate = await context.DocumentoEmpleado.FindAsync(id);
            if (documentoToUpdate == null)
            {
                return NotFound("Documento no encontrado.");
            }

            context.Entry(documentoToUpdate).CurrentValues.SetValues(documentoEmpleado);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DocumentoEmpleadoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return NoContent();
        }

        [HttpPost("{id}/subir-documento")]
        public async Task<IActionResult> SubirDocumento(long id, [FromForm] DocumentoArchivo archivo)
        {
            if (archivo == null || archivo.Archivo.Length == 0)
            {
                return BadRequest("No se ha proporcionado ningún archivo.");
            }

            // Buscar el documento existente
            var documento = await context.DocumentoEmpleado.FindAsync(id);
            if (documento == null)
            {
                return NotFound("Documento no encontrado.");
            }

            // Validar extensiones permitidas para documentos
            var extensionesPermitidas = new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".txt", ".rtf" };
            var extension = Path.GetExtension(archivo.Archivo.FileName).ToLowerInvariant();

            if (!extensionesPermitidas.Contains(extension))
            {
                return BadRequest("El formato de archivo no es válido. Solo se permiten: PDF, DOC, DOCX, XLS, XLSX, TXT, RTF");
            }

            // Validar tamaño del archivo (máximo 10MB para documentos)
            const long tamanoMaximo = 10 * 1024 * 1024; // 10MB
            if (archivo.Archivo.Length > tamanoMaximo)
            {
                return BadRequest("El archivo es demasiado grande. El tamaño máximo permitido es 10MB.");
            }

            // Eliminar documento anterior si existe
            if (!string.IsNullOrEmpty(documento.UrlDocumento))
            {
                var rutaAnterior = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", documento.UrlDocumento.Replace("/", "\\"));
                if (System.IO.File.Exists(rutaAnterior))
                {
                    try
                    {
                        System.IO.File.Delete(rutaAnterior);
                    }
                    catch (Exception ex)
                    {
                        // Log error but continue with upload
                        Console.WriteLine($"Error al eliminar archivo anterior: {ex.Message}");
                    }
                }
            }

            // Generar nombre único para el archivo
            var nombreArchivo = $"{Guid.NewGuid()}{extension}";
            var carpetaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "Documentos", "Empleados");

            // Crear directorio si no existe
            Directory.CreateDirectory(carpetaDestino);

            var rutaFisica = Path.Combine(carpetaDestino, nombreArchivo);

            try
            {
                // Guardar archivo físicamente
                await using var stream = new FileStream(rutaFisica, FileMode.Create);
                await archivo.Archivo.CopyToAsync(stream);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al guardar el archivo: {ex.Message}");
            }

            // Actualizar información en la base de datos
            var rutaWeb = Path.Combine("Uploads", "Documentos", "Empleados", nombreArchivo).Replace("\\", "/");

            documento.UrlDocumento = rutaWeb;
            documento.NombreArchivo = archivo.Archivo.FileName;
            documento.Extension = extension;
            documento.TamanoBytes = archivo.Archivo.Length;
            documento.FechaSubida = DateTime.Now;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Si falla la BD, eliminar el archivo físico
                if (System.IO.File.Exists(rutaFisica))
                {
                    System.IO.File.Delete(rutaFisica);
                }
                return StatusCode(500, $"Error al actualizar la base de datos: {ex.Message}");
            }

            return Ok(new
            {
                mensaje = "Documento subido exitosamente",
                ruta = rutaWeb,
                nombreArchivo = archivo.Archivo.FileName,
                tamano = archivo.Archivo.Length,
                extension = extension
            });
        }

        [HttpDelete("{id}/eliminar-documento")]
        public async Task<IActionResult> EliminarDocumento(long id)
        {
            var documento = await context.DocumentoEmpleado.FindAsync(id);
            if (documento == null)
            {
                return NotFound("Documento no encontrado.");
            }

            // Eliminar archivo físico si existe
            if (!string.IsNullOrEmpty(documento.UrlDocumento))
            {
                var rutaFisica = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", documento.UrlDocumento.Replace("/", "\\"));
                if (System.IO.File.Exists(rutaFisica))
                {
                    try
                    {
                        System.IO.File.Delete(rutaFisica);
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(500, $"Error al eliminar el archivo físico: {ex.Message}");
                    }
                }
            }

            // Limpiar campos relacionados con el archivo
            documento.UrlDocumento = string.Empty;
            documento.NombreArchivo = null;
            documento.Extension = null;
            documento.TamanoBytes = null;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al actualizar la base de datos: {ex.Message}");
            }

            return Ok(new { mensaje = "Documento eliminado exitosamente" });
        }

        [HttpGet("{id}/descargar")]
        public async Task<IActionResult> DescargarDocumento(long id)
        {
            var documento = await context.DocumentoEmpleado.FindAsync(id);
            if (documento == null)
            {
                return NotFound("Documento no encontrado.");
            }

            if (string.IsNullOrEmpty(documento.UrlDocumento))
            {
                return NotFound("El documento no tiene archivo asociado.");
            }

            var rutaFisica = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", documento.UrlDocumento.Replace("/", "\\"));
            if (!System.IO.File.Exists(rutaFisica))
            {
                return NotFound("El archivo físico no existe.");
            }

            var bytes = await System.IO.File.ReadAllBytesAsync(rutaFisica);
            var nombreDescarga = documento.NombreArchivo ?? $"documento{documento.Extension}";

            return File(bytes, "application/octet-stream", nombreDescarga);
        }

        private bool DocumentoEmpleadoExists(long id)
        {
            return context.DocumentoEmpleado.Any(e => e.Id == id);
        }
    }

    public class DocumentoArchivo
    {
        public IFormFile Archivo { get; set; }
    }
}

