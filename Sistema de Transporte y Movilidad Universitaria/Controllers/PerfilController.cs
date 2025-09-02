using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
    public class PerfilController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public PerfilController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Perfil
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Perfil>>> GetPerfiles()
        {
            return Ok(await context.Perfil.ToListAsync());
        }

        // GET: api/Perfil/5a7f9a1f-4b8c-4c9f-8d2b-6f8e7c1a9b0c
        [HttpGet("{id}")]
        public async Task<ActionResult<Perfil>> GetPerfil(Guid id)
        {
            var perfil = await context.Perfil.FindAsync(id);

            if (perfil == null)
            {
                return NotFound("Perfil no encontrado.");
            }

            return Ok(perfil);
        }

        // POST: api/Perfil
        [HttpPost]
        public async Task<ActionResult<Perfil>> PostPerfil([FromBody] Perfil perfil)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == perfil.IdUsuario);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{perfil.IdUsuario}' no existe.");
            }

            var perfilExiste = await context.Perfil.AnyAsync(p => p.IdUsuario == perfil.IdUsuario);
            if (perfilExiste)
            {
                return BadRequest("Ya existe un perfil para este usuario.");
            }

            perfil.Id = Guid.NewGuid();
            context.Perfil.Add(perfil);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetPerfil", new { id = perfil.Id }, perfil);
        }

        // PUT: api/Perfil/5a7f9a1f-4b8c-4c9f-8d2b-6f8e7c1a9b0c
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPerfil(Guid id, [FromBody] Perfil perfil)
        {
            if (id != perfil.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var perfilToUpdate = await context.Perfil.FindAsync(id);
            if (perfilToUpdate == null)
            {
                return NotFound("Perfil no encontrado.");
            }

            if (perfilToUpdate.IdUsuario != perfil.IdUsuario)
            {
                var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == perfil.IdUsuario);
                if (!usuarioExiste)
                {
                    return BadRequest($"El usuario con ID '{perfil.IdUsuario}' no existe.");
                }
                var perfilDuplicado = await context.Perfil.AnyAsync(p => p.IdUsuario == perfil.IdUsuario && p.Id != id);
                if (perfilDuplicado)
                {
                    return BadRequest("Ya existe un perfil para este usuario.");
                }
            }

            context.Entry(perfilToUpdate).CurrentValues.SetValues(perfil);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Perfil.AnyAsync(e => e.Id == id))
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

        [HttpPost("{id}/subir-foto")]
        public async Task<IActionResult> SubirFotoPerfil(Guid id, [FromForm] ArchivoImagen archivo)
        {
            if (archivo == null || archivo.Archivo.Length == 0)
            {
                return BadRequest("No se ha proporcionado ningún archivo.");
            }

            // Verificar que el perfil existe
            var perfil = await context.Perfil.FindAsync(id);
            if (perfil == null)
            {
                return NotFound("Perfil no encontrado.");
            }

            // Validar extensiones permitidas
            var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(archivo.Archivo.FileName).ToLowerInvariant();
            if (!extensionesPermitidas.Contains(extension))
            {
                return BadRequest("El formato de archivo no es válido. Solo se permiten .jpg, .jpeg, .png, .webp");
            }

            // Validar tamaño del archivo (máximo 5MB)
            const long tamanoMaximo = 5 * 1024 * 1024; // 5MB
            if (archivo.Archivo.Length > tamanoMaximo)
            {
                return BadRequest("El archivo es demasiado grande. Tamaño máximo permitido: 5MB");
            }

            try
            {
                // Eliminar imagen anterior si existe
                if (!string.IsNullOrEmpty(perfil.UrlFotoPerfil))
                {
                    var rutaAnterior = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", perfil.UrlFotoPerfil.TrimStart('/'));
                    if (System.IO.File.Exists(rutaAnterior))
                    {
                        System.IO.File.Delete(rutaAnterior);
                    }
                }

                // Generar nombre único para el archivo
                var nombreArchivo = $"perfil_{id}_{Guid.NewGuid()}{extension}";
                var carpetaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "Perfiles");
                Directory.CreateDirectory(carpetaDestino);
                var rutaFisica = Path.Combine(carpetaDestino, nombreArchivo);

                // Guardar archivo físicamente
                await using var stream = new FileStream(rutaFisica, FileMode.Create);
                await archivo.Archivo.CopyToAsync(stream);

                // Generar ruta web
                var rutaWeb = Path.Combine("Uploads", "Perfiles", nombreArchivo).Replace("\\", "/");

                // Actualizar perfil con nueva ruta
                perfil.UrlFotoPerfil = "/" + rutaWeb;
                context.Entry(perfil).State = EntityState.Modified;
                await context.SaveChangesAsync();

                return Ok(new
                {
                    mensaje = "Foto de perfil actualizada correctamente",
                    ruta = perfil.UrlFotoPerfil,
                    perfilId = perfil.Id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al guardar el archivo: {ex.Message}");
            }
        }

        [HttpDelete("{id}/eliminar-foto")]
        public async Task<IActionResult> EliminarFotoPerfil(Guid id)
        {
            var perfil = await context.Perfil.FindAsync(id);
            if (perfil == null)
            {
                return NotFound("Perfil no encontrado.");
            }

            if (string.IsNullOrEmpty(perfil.UrlFotoPerfil))
            {
                return BadRequest("El perfil no tiene foto para eliminar.");
            }

            try
            {
                // Eliminar archivo físico
                var rutaFisica = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", perfil.UrlFotoPerfil.TrimStart('/'));
                if (System.IO.File.Exists(rutaFisica))
                {
                    System.IO.File.Delete(rutaFisica);
                }

                // Actualizar perfil
                perfil.UrlFotoPerfil = null;
                context.Entry(perfil).State = EntityState.Modified;
                await context.SaveChangesAsync();

                return Ok(new { mensaje = "Foto de perfil eliminada correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al eliminar el archivo: {ex.Message}");
            }
        }
    }

    public class ArchivoImagen
    {
        [Required(ErrorMessage = "El archivo es obligatorio")]
        public IFormFile Archivo { get; set; }
    }
}
