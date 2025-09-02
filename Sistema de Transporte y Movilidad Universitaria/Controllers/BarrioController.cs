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
    public class BarrioController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public BarrioController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Barrio
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Barrio>>> GetBarrios()
        {
            return Ok(await context.Barrio.Where(b => !b.IsDeleted).ToListAsync());
        }

        // GET: api/Barrio/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Barrio>> GetBarrio(int id)
        {
            var barrio = await context.Barrio.FindAsync(id);

            // Verifica si el barrio existe y no está eliminado.
            if (barrio == null || barrio.IsDeleted)
            {
                return NotFound("Barrio no encontrado o ha sido eliminado.");
            }

            return Ok(barrio);
        }
        // GET: api/Barrio/nombre/{nombre} (by name)
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<Barrio>> GetBarrioByNombre(string nombre)
        {
            var barrio = await context.Barrio.FirstOrDefaultAsync(b => b.Nombre.ToLower() == nombre.ToLower() && !b.IsDeleted);
            if (barrio == null)
            {
                return NotFound("Barrio no encontrado o ha sido eliminado.");
            }
            return Ok(barrio);
        }

        // GET: api/Barrio/por-municipio/{nombreMunicipio}
        [HttpGet("por-municipio/{nombreMunicipio}")]
        public async Task<ActionResult<IEnumerable<Barrio>>> GetBarriosByMunicipio(string nombreMunicipio)
        {
            var barrios = await context.Barrio
                .Include(b => b.Municipio)
                .Where(b => b.Municipio.Nombre.ToLower() == nombreMunicipio.ToLower() && !b.IsDeleted)
                .ToListAsync();

            if (!barrios.Any())
            {
                return NotFound($"No se encontraron barrios para el municipio '{nombreMunicipio}'.");
            }

            return Ok(barrios);
        }

        // GET: api/Barrio/por-provincia/{nombreProvincia}
        [HttpGet("por-provincia/{nombreProvincia}")]
        public async Task<ActionResult<IEnumerable<Barrio>>> GetBarriosByProvincia(string nombreProvincia)
        {
            var barrios = await context.Barrio
                .Include(b => b.Municipio)
                .ThenInclude(m => m.Provincia)
                .Where(b => b.Municipio.Provincia.Nombre.ToLower() == nombreProvincia.ToLower() && !b.IsDeleted)
                .ToListAsync();

            if (!barrios.Any())
            {
                return NotFound($"No se encontraron barrios para la provincia '{nombreProvincia}'.");
            }

            return Ok(barrios);
        }

        // GET: api/Barrio/por-ciudad/{nombreCiudad}
        [HttpGet("por-ciudad/{nombreCiudad}")]
        public async Task<ActionResult<IEnumerable<Barrio>>> GetBarriosByCiudad(string nombreCiudad)
        {
            var barrios = await context.Barrio
                .Include(b => b.Municipio)
                .ThenInclude(m => m.Provincia)
                .ThenInclude(p => p.Ciudad)
                .Where(b => b.Municipio.Provincia.Ciudad.Nombre.ToLower() == nombreCiudad.ToLower() && !b.IsDeleted)
                .ToListAsync();

            if (!barrios.Any())
            {
                return NotFound($"No se encontraron barrios para la ciudad '{nombreCiudad}'.");
            }

            return Ok(barrios);
        }

        // POST: api/Barrio
        [HttpPost]
        public async Task<ActionResult<Barrio>> PostBarrio([FromBody] BarrioDto barrioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validación de existencia del municipio.
            var municipioExiste = await context.Municipio.AnyAsync(m => m.Id == barrioDto.IdMunicipio && !m.IsDeleted);
            if (!municipioExiste)
            {
                return BadRequest($"El municipio con ID '{barrioDto.IdMunicipio}' no existe o ha sido eliminado.");
            }

            // Validación de duplicados: un barrio no puede tener el mismo nombre en el mismo municipio.
            var barrioExiste = await context.Barrio.AnyAsync(b =>
                b.Nombre.ToLower() == barrioDto.Nombre.ToLower() &&
                b.IdMunicipio == barrioDto.IdMunicipio &&
                !b.IsDeleted);

            if (barrioExiste)
            {
                return BadRequest($"Ya existe un barrio llamado '{barrioDto.Nombre}' en el municipio con ID '{barrioDto.IdMunicipio}'.");
            }

            // Create the database model instance from the DTO
            var barrio = new Barrio
            {
                Nombre = barrioDto.Nombre,
                IdMunicipio = barrioDto.IdMunicipio,
                IsDeleted = false // Set this property internally by the backend
            };

            context.Barrio.Add(barrio);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetBarrio", new { id = barrio.Id }, barrio);
        }

        // POST: api/Barrio/PorNombres
        [HttpPost("PorNombres")]
        public async Task<ActionResult<Barrio>> PostBarrioPorNombres([FromBody] BarrioPorNombresDto barrioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var municipio = await context.Municipio
                .Include(m => m.Provincia)
                .ThenInclude(p => p.Ciudad)
                .FirstOrDefaultAsync(m =>
                    m.Nombre.ToLower() == barrioDto.NombreMunicipio.ToLower() &&
                    m.Provincia.Nombre.ToLower() == barrioDto.NombreProvincia.ToLower() &&
                    m.Provincia.Ciudad.Nombre.ToLower() == barrioDto.NombreCiudad.ToLower() &&
                    !m.IsDeleted);

            if (municipio == null)
            {
                return BadRequest($"El municipio '{barrioDto.NombreMunicipio}' en la provincia '{barrioDto.NombreProvincia}' y ciudad '{barrioDto.NombreCiudad}' no existe o ha sido eliminado.");
            }

            var barrioExiste = await context.Barrio.AnyAsync(b =>
                b.Nombre.ToLower() == barrioDto.NombreBarrio.ToLower() &&
                b.IdMunicipio == municipio.Id &&
                !b.IsDeleted);

            if (barrioExiste)
            {
                return BadRequest($"Ya existe un barrio llamado '{barrioDto.NombreBarrio}' en el municipio '{barrioDto.NombreMunicipio}'.");
            }

            var barrio = new Barrio
            {
                Nombre = barrioDto.NombreBarrio,
                IdMunicipio = municipio.Id,
                IsDeleted = false
            };

            context.Barrio.Add(barrio);
            await context.SaveChangesAsync();
            return CreatedAtAction("GetBarrioById", new { id = barrio.Id }, barrio);
        }
        // PUT: api/Barrio/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBarrio(int id, [FromBody] Barrio barrio)
        {
            if (id != barrio.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var barrioToUpdate = await context.Barrio.FindAsync(id);
            if (barrioToUpdate == null || barrioToUpdate.IsDeleted)
            {
                return NotFound("Barrio no encontrado o ha sido eliminado.");
            }

            // Validación de existencia del municipio si se cambia.
            var municipioExiste = await context.Municipio.AnyAsync(m => m.Id == barrio.IdMunicipio && !m.IsDeleted);
            if (!municipioExiste)
            {
                return BadRequest($"El municipio con ID '{barrio.IdMunicipio}' no existe o ha sido eliminado.");
            }

            // Validación de duplicados para la actualización.
            var barrioDuplicado = await context.Barrio.AnyAsync(b =>
                b.Nombre.ToLower() == barrio.Nombre.ToLower() &&
                b.IdMunicipio == barrio.IdMunicipio &&
                b.Id != id &&
                !b.IsDeleted);

            if (barrioDuplicado)
            {
                return BadRequest($"Ya existe un barrio con el nombre '{barrio.Nombre}' en el municipio con ID '{barrio.IdMunicipio}'.");
            }

            context.Entry(barrioToUpdate).CurrentValues.SetValues(barrio);
            context.Entry(barrioToUpdate).Property(b => b.IsDeleted).IsModified = false; // Asume que IsDeleted existe.

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BarrioExists(id))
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
        // PUT: api/Barrio/nombre/{nombre} (by name)
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutBarrioByNombre(string nombre, [FromBody] BarrioPorNombresDto barrioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var barrioToUpdate = await context.Barrio.FirstOrDefaultAsync(b => b.Nombre.ToLower() == nombre.ToLower() && !b.IsDeleted);
            if (barrioToUpdate == null)
            {
                return NotFound("Barrio no encontrado o ha sido eliminado.");
            }

            var municipio = await context.Municipio
                .Include(m => m.Provincia)
                .ThenInclude(p => p.Ciudad)
                .FirstOrDefaultAsync(m =>
                    m.Nombre.ToLower() == barrioDto.NombreMunicipio.ToLower() &&
                    m.Provincia.Nombre.ToLower() == barrioDto.NombreProvincia.ToLower() &&
                    m.Provincia.Ciudad.Nombre.ToLower() == barrioDto.NombreCiudad.ToLower() &&
                    !m.IsDeleted);

            if (municipio == null)
            {
                return BadRequest($"El municipio '{barrioDto.NombreMunicipio}' en la provincia '{barrioDto.NombreProvincia}' y ciudad '{barrioDto.NombreCiudad}' no existe o ha sido eliminado.");
            }

            var barrioDuplicado = await context.Barrio.AnyAsync(b =>
                b.Nombre.ToLower() == barrioDto.NombreBarrio.ToLower() &&
                b.IdMunicipio == municipio.Id &&
                b.Id != barrioToUpdate.Id &&
                !b.IsDeleted);

            if (barrioDuplicado)
            {
                return BadRequest($"Ya existe un barrio con el nombre '{barrioDto.NombreBarrio}' en el municipio '{barrioDto.NombreMunicipio}'.");
            }

            barrioToUpdate.Nombre = barrioDto.NombreBarrio;
            barrioToUpdate.IdMunicipio = municipio.Id;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BarrioExists(barrioToUpdate.Id))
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
        // DELETE: api/Barrio/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBarrio(int id)
        {
            var barrio = await context.Barrio.FindAsync(id);
            if (barrio == null || barrio.IsDeleted)
            {
                return NotFound("Barrio no encontrado o ya ha sido eliminado.");
            }

            barrio.IsDeleted = true; // Asume la existencia de la propiedad IsDeleted.
            context.Entry(barrio).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }
        // DELETE: api/Barrio/PorNombres (Soft Delete by name)
        [HttpDelete("PorNombres")]
        public async Task<IActionResult> DeleteBarrioPorNombres([FromBody] BarrioPorNombresDto barrioDto)
        {
            var barrio = await context.Barrio
                .Include(b => b.Municipio)
                .ThenInclude(m => m.Provincia)
                .ThenInclude(p => p.Ciudad)
                .FirstOrDefaultAsync(b =>
                    b.Nombre.ToLower() == barrioDto.NombreBarrio.ToLower() &&
                    b.Municipio.Nombre.ToLower() == barrioDto.NombreMunicipio.ToLower() &&
                    b.Municipio.Provincia.Nombre.ToLower() == barrioDto.NombreProvincia.ToLower() &&
                    b.Municipio.Provincia.Ciudad.Nombre.ToLower() == barrioDto.NombreCiudad.ToLower() &&
                    !b.IsDeleted);

            if (barrio == null)
            {
                return NotFound("Barrio no encontrado o ya ha sido eliminado.");
            }

            barrio.IsDeleted = true;
            context.Entry(barrio).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return NoContent();
        }
        private bool BarrioExists(int id)
        {
            return context.Barrio.Any(e => e.Id == id && !e.IsDeleted);
        }
        public class BarrioDto
        {
            [Required(ErrorMessage = "El nombre del barrio es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
            public string Nombre { get; set; }

            [Required(ErrorMessage = "Debe especificarse un municipio asociado.")]
            public int IdMunicipio { get; set; }
        }

        public class BarrioPorNombresDto
        {
            [Required(ErrorMessage = "El nombre del barrio es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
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
