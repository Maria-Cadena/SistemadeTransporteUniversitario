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
    public class CalleController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CalleController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Calle
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Calle>>> GetCalles()
        {
            // Solo devuelve las calles que no están eliminadas.
            return Ok(await context.Calle.Where(c => !c.IsDeleted).ToListAsync());
        }

        // GET: api/Calle/123456789
        [HttpGet("{id}")]
        public async Task<ActionResult<Calle>> GetCalle(long id)
        {
            var calle = await context.Calle.FindAsync(id);

            // Verifica si la calle existe y no está eliminada.
            if (calle == null || calle.IsDeleted)
            {
                return NotFound("Calle no encontrada o ha sido eliminada.");
            }

            return Ok(calle);
        }

        // GET: api/Calle/nombre/{nombre} (by name)
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<Calle>> GetCalleByNombre(string nombre)
        {
            var calle = await context.Calle.FirstOrDefaultAsync(c => c.Nombre.ToLower() == nombre.ToLower() && !c.IsDeleted);
            if (calle == null)
            {
                return NotFound("Calle no encontrada o ha sido eliminada.");
            }
            return Ok(calle);
        }

        // GET: api/Calle/por-barrio/{nombreBarrio}
        [HttpGet("por-barrio/{nombreBarrio}")]
        public async Task<ActionResult<IEnumerable<Calle>>> GetCallesByBarrio(string nombreBarrio)
        {
            var calles = await context.Calle
                .Include(c => c.Barrio)
                .Where(c => c.Barrio.Nombre.ToLower() == nombreBarrio.ToLower() && !c.IsDeleted)
                .ToListAsync();

            if (!calles.Any())
            {
                return NotFound($"No se encontraron calles para el barrio '{nombreBarrio}'.");
            }
            return Ok(calles);
        }

        // GET: api/Calle/por-municipio/{nombreMunicipio}
        [HttpGet("por-municipio/{nombreMunicipio}")]
        public async Task<ActionResult<IEnumerable<Calle>>> GetCallesByMunicipio(string nombreMunicipio)
        {
            var calles = await context.Calle
                .Include(c => c.Barrio)
                .ThenInclude(b => b.Municipio)
                .Where(c => c.Barrio.Municipio.Nombre.ToLower() == nombreMunicipio.ToLower() && !c.IsDeleted)
                .ToListAsync();

            if (!calles.Any())
            {
                return NotFound($"No se encontraron calles para el municipio '{nombreMunicipio}'.");
            }
            return Ok(calles);
        }

        // GET: api/Calle/por-provincia/{nombreProvincia}
        [HttpGet("por-provincia/{nombreProvincia}")]
        public async Task<ActionResult<IEnumerable<Calle>>> GetCallesByProvincia(string nombreProvincia)
        {
            var calles = await context.Calle
                .Include(c => c.Barrio)
                .ThenInclude(b => b.Municipio)
                .ThenInclude(m => m.Provincia)
                .Where(c => c.Barrio.Municipio.Provincia.Nombre.ToLower() == nombreProvincia.ToLower() && !c.IsDeleted)
                .ToListAsync();

            if (!calles.Any())
            {
                return NotFound($"No se encontraron calles para la provincia '{nombreProvincia}'.");
            }
            return Ok(calles);
        }

        // GET: api/Calle/por-ciudad/{nombreCiudad}
        [HttpGet("por-ciudad/{nombreCiudad}")]
        public async Task<ActionResult<IEnumerable<Calle>>> GetCallesByCiudad(string nombreCiudad)
        {
            var calles = await context.Calle
                .Include(c => c.Barrio)
                .ThenInclude(b => b.Municipio)
                .ThenInclude(m => m.Provincia)
                .ThenInclude(p => p.Ciudad)
                .Where(c => c.Barrio.Municipio.Provincia.Ciudad.Nombre.ToLower() == nombreCiudad.ToLower() && !c.IsDeleted)
                .ToListAsync();

            if (!calles.Any())
            {
                return NotFound($"No se encontraron calles para la ciudad '{nombreCiudad}'.");
            }
            return Ok(calles);
        }

        // POST: api/Calle
        [HttpPost]
        public async Task<ActionResult<Calle>> PostCalle([FromBody] CalleDto calleDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var barrioExiste = await context.Barrio.AnyAsync(b => b.Id == calleDto.IdBarrio && !b.IsDeleted);
            if (!barrioExiste)
            {
                return BadRequest($"El barrio con ID '{calleDto.IdBarrio}' no existe o ha sido eliminado.");
            }

            var calleExiste = await context.Calle.AnyAsync(c =>
                c.Nombre.ToLower() == calleDto.Nombre.ToLower() &&
                c.IdBarrio == calleDto.IdBarrio &&
                !c.IsDeleted);

            if (calleExiste)
            {
                return BadRequest($"Ya existe una calle llamada '{calleDto.Nombre}' en el barrio con ID '{calleDto.IdBarrio}'.");
            }

            var calle = new Calle
            {
                Nombre = calleDto.Nombre,
                IdBarrio = calleDto.IdBarrio,
                IsDeleted = false
            };

            context.Calle.Add(calle);
            await context.SaveChangesAsync();
            return CreatedAtAction("GetCalleById", new { id = calle.Id }, calle);
        }

        // POST: api/Calle/PorNombres
        [HttpPost("PorNombres")]
        public async Task<ActionResult<Calle>> PostCallePorNombres([FromBody] CallePorNombresDto calleDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var barrio = await context.Barrio
                .Include(b => b.Municipio)
                .ThenInclude(m => m.Provincia)
                .ThenInclude(p => p.Ciudad)
                .FirstOrDefaultAsync(b =>
                    b.Nombre.ToLower() == calleDto.NombreBarrio.ToLower() &&
                    b.Municipio.Nombre.ToLower() == calleDto.NombreMunicipio.ToLower() &&
                    b.Municipio.Provincia.Nombre.ToLower() == calleDto.NombreProvincia.ToLower() &&
                    b.Municipio.Provincia.Ciudad.Nombre.ToLower() == calleDto.NombreCiudad.ToLower() &&
                    !b.IsDeleted);

            if (barrio == null)
            {
                return BadRequest("El barrio especificado en la jerarquía (Municipio, Provincia, Ciudad) no existe o ha sido eliminado.");
            }

            var calleExiste = await context.Calle.AnyAsync(c =>
                c.Nombre.ToLower() == calleDto.NombreCalle.ToLower() &&
                c.IdBarrio == barrio.Id &&
                !c.IsDeleted);

            if (calleExiste)
            {
                return BadRequest($"Ya existe una calle llamada '{calleDto.NombreCalle}' en el barrio '{calleDto.NombreBarrio}'.");
            }

            var calle = new Calle
            {
                Nombre = calleDto.NombreCalle,
                IdBarrio = barrio.Id,
                IsDeleted = false
            };

            context.Calle.Add(calle);
            await context.SaveChangesAsync();
            return CreatedAtAction("GetCalleById", new { id = calle.Id }, calle);
        }
        [HttpPut("id/{id}")]
        public async Task<IActionResult> PutCalleById(long id, [FromBody] CalleDto calleDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var calleToUpdate = await context.Calle.FindAsync(id);
            if (calleToUpdate == null || calleToUpdate.IsDeleted)
            {
                return NotFound("Calle no encontrada o ha sido eliminada.");
            }

            var barrioExiste = await context.Barrio.AnyAsync(b => b.Id == calleDto.IdBarrio && !b.IsDeleted);
            if (!barrioExiste)
            {
                return BadRequest($"El barrio con ID '{calleDto.IdBarrio}' no existe o ha sido eliminado.");
            }

            var calleDuplicada = await context.Calle.AnyAsync(c =>
                c.Nombre.ToLower() == calleDto.Nombre.ToLower() &&
                c.IdBarrio == calleDto.IdBarrio &&
                c.Id != id &&
                !c.IsDeleted);

            if (calleDuplicada)
            {
                return BadRequest($"Ya existe una calle con el nombre '{calleDto.Nombre}' en el barrio con ID '{calleDto.IdBarrio}'.");
            }

            calleToUpdate.Nombre = calleDto.Nombre;
            calleToUpdate.IdBarrio = calleDto.IdBarrio;
            context.Entry(calleToUpdate).Property(c => c.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CalleExists(id))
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

        // PUT: api/Calle/nombre/{nombre} (by name)
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutCalleByNombre(string nombre, [FromBody] CallePorNombresDto calleDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var calleToUpdate = await context.Calle.FirstOrDefaultAsync(c => c.Nombre.ToLower() == nombre.ToLower() && !c.IsDeleted);
            if (calleToUpdate == null)
            {
                return NotFound("Calle no encontrada o ha sido eliminada.");
            }

            var barrio = await context.Barrio
                .Include(b => b.Municipio)
                .ThenInclude(m => m.Provincia)
                .ThenInclude(p => p.Ciudad)
                .FirstOrDefaultAsync(b =>
                    b.Nombre.ToLower() == calleDto.NombreBarrio.ToLower() &&
                    b.Municipio.Nombre.ToLower() == calleDto.NombreMunicipio.ToLower() &&
                    b.Municipio.Provincia.Nombre.ToLower() == calleDto.NombreProvincia.ToLower() &&
                    b.Municipio.Provincia.Ciudad.Nombre.ToLower() == calleDto.NombreCiudad.ToLower() &&
                    !b.IsDeleted);

            if (barrio == null)
            {
                return BadRequest("El barrio especificado en la jerarquía (Municipio, Provincia, Ciudad) no existe o ha sido eliminado.");
            }

            var calleDuplicada = await context.Calle.AnyAsync(c =>
                c.Nombre.ToLower() == calleDto.NombreCalle.ToLower() &&
                c.IdBarrio == barrio.Id &&
                c.Id != calleToUpdate.Id &&
                !c.IsDeleted);

            if (calleDuplicada)
            {
                return BadRequest($"Ya existe una calle con el nombre '{calleDto.NombreCalle}' en el barrio '{calleDto.NombreBarrio}'.");
            }

            calleToUpdate.Nombre = calleDto.NombreCalle;
            calleToUpdate.IdBarrio = barrio.Id;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CalleExists(calleToUpdate.Id))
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

        // DELETE: api/Calle/123456789 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCalle(long id)
        {
            var calle = await context.Calle.FindAsync(id);
            if (calle == null || calle.IsDeleted)
            {
                return NotFound("Calle no encontrada o ya ha sido eliminada.");
            }

            calle.IsDeleted = true; // Asume la existencia de la propiedad IsDeleted.
            context.Entry(calle).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Calle/PorNombres (Soft Delete by name)
        [HttpDelete("PorNombres")]
        public async Task<IActionResult> DeleteCallePorNombres([FromBody] CallePorNombresDto calleDto)
        {
            var calle = await context.Calle
                .Include(c => c.Barrio)
                .ThenInclude(b => b.Municipio)
                .ThenInclude(m => m.Provincia)
                .ThenInclude(p => p.Ciudad)
                .FirstOrDefaultAsync(c =>
                    c.Nombre.ToLower() == calleDto.NombreCalle.ToLower() &&
                    c.Barrio.Nombre.ToLower() == calleDto.NombreBarrio.ToLower() &&
                    c.Barrio.Municipio.Nombre.ToLower() == calleDto.NombreMunicipio.ToLower() &&
                    c.Barrio.Municipio.Provincia.Nombre.ToLower() == calleDto.NombreProvincia.ToLower() &&
                    c.Barrio.Municipio.Provincia.Ciudad.Nombre.ToLower() == calleDto.NombreCiudad.ToLower() &&
                    !c.IsDeleted);

            if (calle == null)
            {
                return NotFound("Calle no encontrada o ya ha sido eliminada.");
            }

            calle.IsDeleted = true;
            context.Entry(calle).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return NoContent();
        }

        private bool CalleExists(long id)
        {
            return context.Calle.Any(e => e.Id == id && !e.IsDeleted);
        }
        public class CalleDto
        {
            [Required(ErrorMessage = "El nombre de la calle es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
            public string Nombre { get; set; }

            [Required(ErrorMessage = "Debe especificarse un barrio asociado.")]
            public int IdBarrio { get; set; }
        }

        public class CallePorNombresDto
        {
            [Required(ErrorMessage = "El nombre de la calle es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
            public string NombreCalle { get; set; }

            [Required(ErrorMessage = "El nombre del barrio es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre del barrio debe tener entre 2 y 100 caracteres.")]
            public string NombreBarrio { get; set; }

            [Required(ErrorMessage = "El nombre del municipio es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre del municipio debe tener entre 2 y 100 caracteres.")]
            public string NombreMunicipio { get; set; }

            [Required(ErrorMessage = "El nombre de la provincia es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre de la provincia debe tener entre 2 y 100 caracteres.")]
            public string NombreProvincia { get; set; }

            [Required(ErrorMessage = "El nombre de la ciudad es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre de la ciudad debe tener entre 2 y 100 caracteres.")]
            public string NombreCiudad { get; set; }
        }
    }
}
