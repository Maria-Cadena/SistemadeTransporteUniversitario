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
    public class ProvinciaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ProvinciaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Provincias
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Provincia>>> GetProvincias()
        {
            return Ok(await context.Provincia.Where(p => !p.IsDeleted).ToListAsync());
        }

        // GET: api/Provincia/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Provincia>> GetProvincia(int id)
        {
            var provincia = await context.Provincia.FindAsync(id);

            if (provincia == null || provincia.IsDeleted)
            {
                return NotFound("Provincia no encontrada o ha sido eliminada.");
            }

            return Ok(provincia);
        }

        // GET: api/Provincia/por-ciudad/{nombreCiudad}
        [HttpGet("porciudad/{nombreCiudad}")]
        public async Task<ActionResult<IEnumerable<Provincia>>> GetProvinciasByCiudad(string nombreCiudad)
        {
            var provincias = await context.Provincia
                .Include(p => p.Ciudad) // Ensure you are including the Ciudad entity
                .Where(p => p.Ciudad.Nombre.ToLower() == nombreCiudad.ToLower() && !p.IsDeleted)
                .ToListAsync();

            if (provincias == null || !provincias.Any())
            {
                return NotFound($"No se encontraron provincias para la ciudad '{nombreCiudad}' o la ciudad no existe.");
            }

            return Ok(provincias);
        }

        // POST: api/Provincia
        [HttpPost]
        public async Task<ActionResult<Provincia>> PostProvincia([FromBody] ProvinciaDto provinciaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ciudadExiste = await context.Ciudad.AnyAsync(c => c.Id == provinciaDto.IdCiudad && !c.IsDeleted);
            if (!ciudadExiste)
            {
                return BadRequest($"La ciudad con ID '{provinciaDto.IdCiudad}' no existe o ha sido eliminada.");
            }

            var provinciaExiste = await context.Provincia.AnyAsync(p =>
                p.Nombre.ToLower() == provinciaDto.Nombre.ToLower() &&
                p.IdCiudad == provinciaDto.IdCiudad &&
                !p.IsDeleted);

            if (provinciaExiste)
            {
                return BadRequest($"Ya existe una provincia llamada '{provinciaDto.Nombre}' en la ciudad con ID '{provinciaDto.IdCiudad}'.");
            }

            var provincia = new Provincia
            {
                Nombre = provinciaDto.Nombre,
                IdCiudad = provinciaDto.IdCiudad,
                IsDeleted = false // Correctly set by the backend
            };

            context.Provincia.Add(provincia);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetProvinciaById", new { id = provincia.Id }, provincia);
        }
        [HttpPost("PorNombreCiudad")]
        public async Task<ActionResult<Provincia>> PostProvinciaPorNombreCiudad([FromBody] ProvinciaPorNombreCiudadDto provinciaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ciudad = await context.Ciudad.FirstOrDefaultAsync(c => c.Nombre.ToLower() == provinciaDto.NombreCiudad.ToLower() && !c.IsDeleted);
            if (ciudad == null)
            {
                return BadRequest($"La ciudad con nombre '{provinciaDto.NombreCiudad}' no existe o ha sido eliminada.");
            }

            var provinciaExiste = await context.Provincia.AnyAsync(p =>
                p.Nombre.ToLower() == provinciaDto.NombreProvincia.ToLower() &&
                p.IdCiudad == ciudad.Id &&
                !p.IsDeleted);

            if (provinciaExiste)
            {
                return BadRequest($"Ya existe una provincia llamada '{provinciaDto.NombreProvincia}' en la ciudad '{provinciaDto.NombreCiudad}'.");
            }

            var provincia = new Provincia
            {
                Nombre = provinciaDto.NombreProvincia,
                IdCiudad = ciudad.Id,
                IsDeleted = false
            };

            context.Provincia.Add(provincia);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetProvinciaById", new { id = provincia.Id }, provincia);
        }
        // PUT: api/Provincia/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProvincia(int id, [FromBody] Provincia provincia)
        {
            if (id != provincia.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var provinciaToUpdate = await context.Provincia.FindAsync(id);
            if (provinciaToUpdate == null || provinciaToUpdate.IsDeleted)
            {
                return NotFound("Provincia no encontrada o ha sido eliminada.");
            }

            // Validación de existencia de la ciudad si se cambia.
            var ciudadExiste = await context.Ciudad.AnyAsync(c => c.Id == provincia.IdCiudad && !c.IsDeleted);
            if (!ciudadExiste)
            {
                return BadRequest($"La ciudad con ID '{provincia.IdCiudad}' no existe o ha sido eliminada.");
            }

            // Validación de duplicados para la actualización.
            var provinciaDuplicada = await context.Provincia.AnyAsync(p =>
                p.Nombre.ToLower() == provincia.Nombre.ToLower() &&
                p.IdCiudad == provincia.IdCiudad &&
                p.Id != id &&
                !p.IsDeleted);

            if (provinciaDuplicada)
            {
                return BadRequest($"Ya existe una provincia con el nombre '{provincia.Nombre}' en la ciudad con ID '{provincia.IdCiudad}'.");
            }

            context.Entry(provinciaToUpdate).CurrentValues.SetValues(provincia);
            context.Entry(provinciaToUpdate).Property(p => p.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProvinciaExists(id))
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
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutProvinciaByNombre(string nombre, [FromBody] ProvinciaDto provinciaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var provinciaToUpdate = await context.Provincia.FirstOrDefaultAsync(p => p.Nombre.ToLower() == nombre.ToLower() && !p.IsDeleted);
            if (provinciaToUpdate == null)
            {
                return NotFound("Provincia no encontrada o ha sido eliminada.");
            }

            var ciudadExiste = await context.Ciudad.AnyAsync(c => c.Id == provinciaDto.IdCiudad && !c.IsDeleted);
            if (!ciudadExiste)
            {
                return BadRequest($"La ciudad con ID '{provinciaDto.IdCiudad}' no existe o ha sido eliminada.");
            }

            var provinciaDuplicada = await context.Provincia.AnyAsync(p =>
                p.Nombre.ToLower() == provinciaDto.Nombre.ToLower() &&
                p.IdCiudad == provinciaDto.IdCiudad &&
                p.Id != provinciaToUpdate.Id &&
                !p.IsDeleted);

            if (provinciaDuplicada)
            {
                return BadRequest($"Ya existe una provincia con el nombre '{provinciaDto.Nombre}' en la ciudad con ID '{provinciaDto.IdCiudad}'.");
            }

            provinciaToUpdate.Nombre = provinciaDto.Nombre;
            provinciaToUpdate.IdCiudad = provinciaDto.IdCiudad;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProvinciaExists(provinciaToUpdate.Id))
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
        // DELETE: api/Provincia/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProvincia(int id)
        {
            var provincia = await context.Provincia.FindAsync(id);
            if (provincia == null || provincia.IsDeleted)
            {
                return NotFound("Provincia no encontrada o ya ha sido eliminada.");
            }

            provincia.IsDeleted = true;
            context.Entry(provincia).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }
        [HttpDelete("nombre/{nombre}")]
        public async Task<IActionResult> DeleteProvinciaByNombre(string nombre)
        {
            var provincia = await context.Provincia.FirstOrDefaultAsync(p => p.Nombre.ToLower() == nombre.ToLower() && !p.IsDeleted);
            if (provincia == null)
            {
                return NotFound("Provincia no encontrada o ya ha sido eliminada.");
            }

            provincia.IsDeleted = true;
            context.Entry(provincia).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }
        private bool ProvinciaExists(int id)
        {
            return context.Provincia.Any(e => e.Id == id && !e.IsDeleted);
        }
        public class ProvinciaPorNombreCiudadDto
        {
            [Required(ErrorMessage = "El nombre de la provincia es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
            public string NombreProvincia { get; set; }

            [Required(ErrorMessage = "El nombre de la ciudad es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre de la ciudad debe tener entre 2 y 100 caracteres.")]
            public string NombreCiudad { get; set; }
        }
        public class ProvinciaDto
        {
            [Required(ErrorMessage = "El nombre de la provincia es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
            [RegularExpression(@"^[a-zA-ZÁÉÍÓÚáéíóúñÑ\s'-]+$", ErrorMessage = "El nombre solo puede contener letras y espacios.")]
            public string Nombre { get; set; }

            [Required(ErrorMessage = "Debe especificarse una ciudad asociada.")]
            public int IdCiudad { get; set; }
        }
    }
}
