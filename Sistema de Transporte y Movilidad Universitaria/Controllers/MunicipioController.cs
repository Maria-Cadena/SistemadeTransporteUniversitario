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
    public class MunicipioController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public MunicipioController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Municipio>>> GetMunicipios()
        {
            // Solo devuelve los municipios que no están eliminados.
            return Ok(await context.Municipio.Where(m => !m.IsDeleted).ToListAsync());
        }

        // GET: api/Municipio/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Municipio>> GetMunicipio(int id)
        {
            var municipio = await context.Municipio.FindAsync(id);

            // Verifica si el municipio existe y no está eliminado.
            if (municipio == null || municipio.IsDeleted)
            {
                return NotFound("Municipio no encontrado o ha sido eliminado.");
            }

            return Ok(municipio);
        }

        // GET: api/Municipio/nombre/{nombre} (by name)
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<Municipio>> GetMunicipioByNombre(string nombre)
        {
            var municipio = await context.Municipio.FirstOrDefaultAsync(m => m.Nombre.ToLower() == nombre.ToLower() && !m.IsDeleted);

            if (municipio == null)
            {
                return NotFound("Municipio no encontrado o ha sido eliminado.");
            }

            return Ok(municipio);
        }

        // GET: api/Municipio/por-provincia/{nombreProvincia}
        [HttpGet("por-provincia/{nombreProvincia}")]
        public async Task<ActionResult<IEnumerable<Municipio>>> GetMunicipiosByProvincia(string nombreProvincia)
        {
            var municipios = await context.Municipio
                .Include(m => m.Provincia)
                .Where(m => m.Provincia.Nombre.ToLower() == nombreProvincia.ToLower() && !m.IsDeleted)
                .ToListAsync();

            if (!municipios.Any())
            {
                return NotFound($"No se encontraron municipios para la provincia '{nombreProvincia}'.");
            }

            return Ok(municipios);
        }

        // GET: api/Municipio/por-ciudad/{nombreCiudad}
        [HttpGet("por-ciudad/{nombreCiudad}")]
        public async Task<ActionResult<IEnumerable<Municipio>>> GetMunicipiosByCiudad(string nombreCiudad)
        {
            var municipios = await context.Municipio
                .Include(m => m.Provincia)
                .ThenInclude(p => p.Ciudad)
                .Where(m => m.Provincia.Ciudad.Nombre.ToLower() == nombreCiudad.ToLower() && !m.IsDeleted)
                .ToListAsync();

            if (!municipios.Any())
            {
                return NotFound($"No se encontraron municipios para la ciudad '{nombreCiudad}'.");
            }

            return Ok(municipios);
        }

        // POST: api/Municipio (using ID)
        [HttpPost]
        public async Task<ActionResult<Municipio>> PostMunicipio([FromBody] MunicipioDto municipioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var provinciaExiste = await context.Provincia.AnyAsync(p => p.Id == municipioDto.IdProvincia && !p.IsDeleted);
            if (!provinciaExiste)
            {
                return BadRequest($"La provincia con ID '{municipioDto.IdProvincia}' no existe o ha sido eliminada.");
            }

            var municipioExiste = await context.Municipio.AnyAsync(m =>
                m.Nombre.ToLower() == municipioDto.Nombre.ToLower() &&
                m.IdProvincia == municipioDto.IdProvincia &&
                !m.IsDeleted);

            if (municipioExiste)
            {
                return BadRequest($"Ya existe un municipio llamado '{municipioDto.Nombre}' en la provincia con ID '{municipioDto.IdProvincia}'.");
            }

            var municipio = new Municipio
            {
                Nombre = municipioDto.Nombre,
                IdProvincia = municipioDto.IdProvincia,
                IsDeleted = false // Correctly set by the backend
            };

            context.Municipio.Add(municipio);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetMunicipioById", new { id = municipio.Id }, municipio);
        }

        // POST: api/Municipio/PorNombres (using names)
        [HttpPost("PorNombres")]
        public async Task<ActionResult<Municipio>> PostMunicipioPorNombres([FromBody] MunicipioPorNombresDto municipioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var provincia = await context.Provincia
                .Include(p => p.Ciudad)
                .FirstOrDefaultAsync(p =>
                    p.Nombre.ToLower() == municipioDto.NombreProvincia.ToLower() &&
                    p.Ciudad.Nombre.ToLower() == municipioDto.NombreCiudad.ToLower() &&
                    !p.IsDeleted);

            if (provincia == null)
            {
                return BadRequest($"La provincia '{municipioDto.NombreProvincia}' en la ciudad '{municipioDto.NombreCiudad}' no existe o ha sido eliminada.");
            }

            var municipioExiste = await context.Municipio.AnyAsync(m =>
                m.Nombre.ToLower() == municipioDto.NombreMunicipio.ToLower() &&
                m.IdProvincia == provincia.Id &&
                !m.IsDeleted);

            if (municipioExiste)
            {
                return BadRequest($"Ya existe un municipio llamado '{municipioDto.NombreMunicipio}' en la provincia '{municipioDto.NombreProvincia}'.");
            }

            var municipio = new Municipio
            {
                Nombre = municipioDto.NombreMunicipio,
                IdProvincia = provincia.Id,
                IsDeleted = false
            };

            context.Municipio.Add(municipio);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetMunicipioById", new { id = municipio.Id }, municipio);
        }

        // PUT: api/Municipio/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMunicipio(int id, [FromBody] Municipio municipio)
        {
            if (id != municipio.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var municipioToUpdate = await context.Municipio.FindAsync(id);
            if (municipioToUpdate == null || municipioToUpdate.IsDeleted)
            {
                return NotFound("Municipio no encontrado o ha sido eliminado.");
            }

            // Validación de existencia de la provincia si se cambia.
            var provinciaExiste = await context.Provincia.AnyAsync(p => p.Id == municipio.Id && !p.IsDeleted);
            if (!provinciaExiste)
            {
                return BadRequest($"La provincia con ID '{municipio.IdProvincia}' no existe o ha sido eliminada.");
            }

            // Validación de duplicados para la actualización.
            var municipioDuplicado = await context.Municipio.AnyAsync(m =>
                m.Nombre.ToLower() == municipio.Nombre.ToLower() &&
                m.IdProvincia == municipio.IdProvincia &&
                m.Id != id &&
                !m.IsDeleted);

            if (municipioDuplicado)
            {
                return BadRequest($"Ya existe un municipio con el nombre '{municipio.Nombre}' en la provincia con ID '{municipio.IdProvincia}'.");
            }

            context.Entry(municipioToUpdate).CurrentValues.SetValues(municipio);
            context.Entry(municipioToUpdate).Property(m => m.IsDeleted).IsModified = false; // Asume que IsDeleted existe.

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MunicipioExists(id))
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
        public async Task<IActionResult> PutMunicipioByNombre(string nombre, [FromBody] MunicipioPorNombresDto municipioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var municipioToUpdate = await context.Municipio.FirstOrDefaultAsync(m => m.Nombre.ToLower() == nombre.ToLower() && !m.IsDeleted);
            if (municipioToUpdate == null)
            {
                return NotFound("Municipio no encontrado o ha sido eliminado.");
            }

            var provincia = await context.Provincia
                .Include(p => p.Ciudad)
                .FirstOrDefaultAsync(p =>
                    p.Nombre.ToLower() == municipioDto.NombreProvincia.ToLower() &&
                    p.Ciudad.Nombre.ToLower() == municipioDto.NombreCiudad.ToLower() &&
                    !p.IsDeleted);

            if (provincia == null)
            {
                return BadRequest($"La provincia '{municipioDto.NombreProvincia}' en la ciudad '{municipioDto.NombreCiudad}' no existe o ha sido eliminada.");
            }

            var municipioDuplicado = await context.Municipio.AnyAsync(m =>
                m.Nombre.ToLower() == municipioDto.NombreMunicipio.ToLower() &&
                m.IdProvincia == provincia.Id &&
                m.Id != municipioToUpdate.Id &&
                !m.IsDeleted);

            if (municipioDuplicado)
            {
                return BadRequest($"Ya existe un municipio con el nombre '{municipioDto.NombreMunicipio}' en la provincia '{municipioDto.NombreProvincia}'.");
            }

            municipioToUpdate.Nombre = municipioDto.NombreMunicipio;
            municipioToUpdate.IdProvincia = provincia.Id;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MunicipioExists(municipioToUpdate.Id))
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
        // DELETE: api/Municipio/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMunicipio(int id)
        {
            var municipio = await context.Municipio.FindAsync(id);
            if (municipio == null || municipio.IsDeleted)
            {
                return NotFound("Municipio no encontrado o ya ha sido eliminado.");
            }

            municipio.IsDeleted = true;
            context.Entry(municipio).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }
        // DELETE: api/Municipio/PorNombres (Soft Delete)
        [HttpDelete("PorNombres")]
        public async Task<IActionResult> DeleteMunicipioPorNombres([FromBody] MunicipioPorNombresDto municipioDto)
        {
            var municipio = await context.Municipio
                .Include(m => m.Provincia)
                .ThenInclude(p => p.Ciudad)
                .FirstOrDefaultAsync(m =>
                    m.Nombre.ToLower() == municipioDto.NombreMunicipio.ToLower() &&
                    m.Provincia.Nombre.ToLower() == municipioDto.NombreProvincia.ToLower() &&
                    m.Provincia.Ciudad.Nombre.ToLower() == municipioDto.NombreCiudad.ToLower() &&
                    !m.IsDeleted);

            if (municipio == null)
            {
                return NotFound("Municipio no encontrado o ya ha sido eliminado.");
            }

            municipio.IsDeleted = true;
            context.Entry(municipio).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }
        private bool MunicipioExists(int id)
        {
            return context.Municipio.Any(e => e.Id == id && !e.IsDeleted);
        }
        public class MunicipioDto
        {
            [Required(ErrorMessage = "El nombre del municipio es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
            public string Nombre { get; set; }

            [Required(ErrorMessage = "Debe especificarse una provincia asociada.")]
            public int IdProvincia { get; set; }
        }
        public class MunicipioPorNombresDto
        {
            [Required(ErrorMessage = "El nombre del municipio es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
            public string NombreMunicipio { get; set; }

            [Required(ErrorMessage = "El nombre de la provincia es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
            public string NombreProvincia { get; set; }

            [Required(ErrorMessage = "El nombre de la ciudad es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
            public string NombreCiudad { get; set; }
        }
    }
}
