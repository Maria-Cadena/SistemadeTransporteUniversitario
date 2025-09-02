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
    public class EmpresaTransporteController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public EmpresaTransporteController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/EmpresaTransporte
        // Devuelve solo las empresas activas.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmpresaTransporte>>> GetEmpresasTransporte()
        {
            return Ok(await context.EmpresaTransporte.Where(e => e.EsActiva).ToListAsync());
        }

        // GET: api/EmpresaTransporte/5
        // Devuelve una empresa, esté activa o no.
        [HttpGet("{id}")]
        public async Task<ActionResult<EmpresaTransporte>> GetEmpresaTransporte(int id)
        {
            var empresaTransporte = await context.EmpresaTransporte.FindAsync(id);

            if (empresaTransporte == null)
            {
                return NotFound("Empresa de transporte no encontrada.");
            }

            return Ok(empresaTransporte);
        }

        // GET: api/EmpresaTransporte/all
        // Devuelve todas las empresas, incluyendo las inactivas, para fines administrativos.
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<EmpresaTransporte>>> GetAllEmpresasTransporte()
        {
            return Ok(await context.EmpresaTransporte.ToListAsync());
        }

        // POST: api/EmpresaTransporte
        [HttpPost]
        public async Task<ActionResult<EmpresaTransporte>> PostEmpresaTransporte([FromBody] EmpresaTransporte empresaTransporte)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.EmpresaTransporte.AnyAsync(e => e.Nombre.ToLower() == empresaTransporte.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe una empresa de transporte con el mismo nombre.");
            }

            empresaTransporte.EsActiva = true;
            context.EmpresaTransporte.Add(empresaTransporte);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetEmpresaTransporte", new { id = empresaTransporte.Id }, empresaTransporte);
        }

        // PUT: api/EmpresaTransporte/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmpresaTransporte(int id, [FromBody] EmpresaTransporte empresaTransporte)
        {
            if (id != empresaTransporte.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var empresaToUpdate = await context.EmpresaTransporte.FindAsync(id);
            if (empresaToUpdate == null)
            {
                return NotFound("Empresa de transporte no encontrada.");
            }

            var nombreDuplicado = await context.EmpresaTransporte.AnyAsync(e =>
                e.Nombre.ToLower() == empresaTransporte.Nombre.ToLower() && e.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otra empresa de transporte con el mismo nombre.");
            }

            context.Entry(empresaToUpdate).CurrentValues.SetValues(empresaTransporte);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.EmpresaTransporte.AnyAsync(e => e.Id == id))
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

        // DELETE: api/EmpresaTransporte/5
        // Realiza un borrado lógico (soft delete).
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmpresaTransporte(int id)
        {
            var empresaTransporte = await context.EmpresaTransporte.FindAsync(id);
            if (empresaTransporte == null)
            {
                return NotFound("Empresa de transporte no encontrada.");
            }

            if (!empresaTransporte.EsActiva)
            {
                return BadRequest("La empresa de transporte ya se encuentra inactiva.");
            }

            if (!string.IsNullOrEmpty(empresaTransporte.UrlLogo))
            {
                var rutaFisica = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", empresaTransporte.UrlLogo);
                if (System.IO.File.Exists(rutaFisica))
                {
                    System.IO.File.Delete(rutaFisica);
                }
            }

            empresaTransporte.EsActiva = false;
            context.Entry(empresaTransporte).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("{id}/subir-logo")]
        public async Task<IActionResult> SubirLogo(int id, [FromForm] LogoEmpresa archivo)
        {
            if (archivo == null || archivo.Archivo.Length == 0)
            {
                return BadRequest("No se ha proporcionado ningún archivo.");
            }

            var empresa = await context.EmpresaTransporte.FindAsync(id);
            if (empresa == null)
            {
                return NotFound("Empresa de transporte no encontrada.");
            }

            // Validar extensiones permitidas
            var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".svg", ".webp" };
            var extension = Path.GetExtension(archivo.Archivo.FileName).ToLowerInvariant();
            if (!extensionesPermitidas.Contains(extension))
            {
                return BadRequest("El formato de archivo no es válido. Solo se permiten .jpg, .jpeg, .png, .svg, .webp");
            }

            // Validar tamaño del archivo (máximo 5MB)
            if (archivo.Archivo.Length > 5 * 1024 * 1024)
            {
                return BadRequest("El archivo es demasiado grande. El tamaño máximo permitido es 5MB.");
            }

            // Eliminar logo anterior si existe
            if (!string.IsNullOrEmpty(empresa.UrlLogo))
            {
                var rutaAnterior = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", empresa.UrlLogo);
                if (System.IO.File.Exists(rutaAnterior))
                {
                    System.IO.File.Delete(rutaAnterior);
                }
            }

            // Subir nuevo archivo
            var nombreArchivo = $"{Guid.NewGuid()}{extension}";
            var carpetaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "Empresas");
            Directory.CreateDirectory(carpetaDestino);
            var rutaFisica = Path.Combine(carpetaDestino, nombreArchivo);

            try
            {
                await using var stream = new FileStream(rutaFisica, FileMode.Create);
                await archivo.Archivo.CopyToAsync(stream);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al guardar el archivo: {ex.Message}");
            }

            var rutaWeb = Path.Combine("Uploads", "Empresas", nombreArchivo).Replace("\\", "/");

            // Actualizar la empresa con la nueva ruta del logo
            empresa.UrlLogo = rutaWeb;
            context.Entry(empresa).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return Ok(new { ruta = rutaWeb, mensaje = "Logo subido correctamente" });
        }

        [HttpDelete("{id}/eliminar-logo")]
        public async Task<IActionResult> EliminarLogo(int id)
        {
            var empresa = await context.EmpresaTransporte.FindAsync(id);
            if (empresa == null)
            {
                return NotFound("Empresa de transporte no encontrada.");
            }

            if (string.IsNullOrEmpty(empresa.UrlLogo))
            {
                return BadRequest("La empresa no tiene un logo asignado.");
            }

            // Eliminar archivo físico
            var rutaFisica = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", empresa.UrlLogo);
            if (System.IO.File.Exists(rutaFisica))
            {
                System.IO.File.Delete(rutaFisica);
            }

            // Actualizar la base de datos
            empresa.UrlLogo = null;
            context.Entry(empresa).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return Ok(new { mensaje = "Logo eliminado correctamente" });
        }
    }

    public class LogoEmpresa
    {
        public IFormFile Archivo { get; set; }
    }
}
