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
    public class FacultadController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public FacultadController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Facultad
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Facultad>>> GetFacultades()
        {
            // Se filtran los resultados para mostrar solo las facultades no eliminadas.
            return Ok(await context.Facultad.Where(f => !f.IsDeleted).ToListAsync());
        }

        // GET: api/Facultad/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Facultad>>> GetAllFacultades()
        {
            // Devuelve todas las facultades, incluyendo las eliminadas lógicamente.
            return Ok(await context.Facultad.ToListAsync());
        }

        // GET: api/Facultad/deleted
        [HttpGet("deleted")]
        public async Task<ActionResult<IEnumerable<Facultad>>> GetDeletedFacultades()
        {
            // Devuelve solo las facultades que han sido eliminadas lógicamente.
            return Ok(await context.Facultad.Where(f => f.IsDeleted).ToListAsync());
        }

        // GET: api/Facultad/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Facultad>> GetFacultad(int id)
        {
            var facultad = await context.Facultad.FindAsync(id);

            // Se verifica si la facultad existe y no ha sido eliminada.
            if (facultad == null || facultad.IsDeleted)
            {
                return NotFound("Facultad no encontrada o ha sido eliminada.");
            }

            return Ok(facultad);
        }

        // GET: api/Facultad/nombre/nombre_facultad
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<Facultad>> GetFacultadPorNombre(string nombre)
        {
            var facultad = await context.Facultad.FirstOrDefaultAsync(f => f.Nombre.ToLower() == nombre.ToLower() && !f.IsDeleted);

            if (facultad == null)
            {
                return NotFound("Facultad no encontrada o ha sido eliminada.");
            }

            return Ok(facultad);
        }

        // GET: api/Facultad/campus/5
        [HttpGet("campus/{idCampus}")]
        public async Task<ActionResult<IEnumerable<Facultad>>> GetFacultadesPorCampus(int idCampus)
        {
            var campusExiste = await context.Campus.AnyAsync(c => c.Id == idCampus && !c.IsDeleted);
            if (!campusExiste)
            {
                return NotFound($"El campus con ID '{idCampus}' no existe o ha sido eliminado.");
            }

            var facultadesPorCampus = await context.Facultad
                .Where(f => f.IdCampus == idCampus && !f.IsDeleted)
                .ToListAsync();

            if (!facultadesPorCampus.Any())
            {
                return NotFound($"No se encontraron facultades para el campus con ID '{idCampus}'.");
            }

            return Ok(facultadesPorCampus);
        }

        // POST: api/Facultad
        [HttpPost]
        public async Task<ActionResult<Facultad>> PostFacultad([FromBody] FacultadDto facultadDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validar la existencia del Campus.
            var campusExiste = await context.Campus.AnyAsync(c => c.Id == facultadDto.IdCampus && !c.IsDeleted);
            if (!campusExiste)
            {
                return BadRequest($"El campus con ID '{facultadDto.IdCampus}' no existe o ha sido eliminado.");
            }

            // Validación de unicidad: el nombre de la facultad debe ser único dentro de un campus (y no eliminada).
            var facultadExiste = await context.Facultad.AnyAsync(f =>
                f.Nombre.ToLower() == facultadDto.Nombre.ToLower() &&
                f.IdCampus == facultadDto.IdCampus &&
                !f.IsDeleted);

            if (facultadExiste)
            {
                return BadRequest($"Ya existe una facultad con el nombre '{facultadDto.Nombre}' en este campus.");
            }

            var facultad = new Facultad
            {
                Nombre = facultadDto.Nombre,
                IdCampus = facultadDto.IdCampus,
                IsDeleted = false
            };

            context.Facultad.Add(facultad);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetFacultad", new { id = facultad.Id }, facultad);
        }

        // PUT: api/Facultad/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFacultad(int id, [FromBody] FacultadDto facultadDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var facultadToUpdate = await context.Facultad.FindAsync(id);
            if (facultadToUpdate == null || facultadToUpdate.IsDeleted)
            {
                return NotFound("Facultad no encontrada o ha sido eliminada.");
            }

            // Validar la existencia de la entidad relacionada si se cambia.
            var campusExiste = await context.Campus.AnyAsync(c => c.Id == facultadDto.IdCampus && !c.IsDeleted);
            if (!campusExiste)
            {
                return BadRequest($"El campus con ID '{facultadDto.IdCampus}' no existe o ha sido eliminado.");
            }

            // Validación de unicidad para la actualización, excluyendo la facultad actual y las eliminadas.
            var facultadDuplicada = await context.Facultad.AnyAsync(f =>
                f.Nombre.ToLower() == facultadDto.Nombre.ToLower() &&
                f.IdCampus == facultadDto.IdCampus &&
                f.Id != id &&
                !f.IsDeleted);

            if (facultadDuplicada)
            {
                return BadRequest($"Ya existe otra facultad con el nombre '{facultadDto.Nombre}' en este campus.");
            }

            facultadToUpdate.Nombre = facultadDto.Nombre;
            facultadToUpdate.IdCampus = facultadDto.IdCampus;

            context.Entry(facultadToUpdate).State = EntityState.Modified;
            context.Entry(facultadToUpdate).Property(f => f.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FacultadExists(id))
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

        // PUT: api/Facultad/nombre/{nombre}
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutFacultadPorNombre(string nombre, [FromBody] FacultadDto facultadDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var facultadToUpdate = await context.Facultad.FirstOrDefaultAsync(f => f.Nombre.ToLower() == nombre.ToLower() && !f.IsDeleted);
            if (facultadToUpdate == null)
            {
                return NotFound("Facultad no encontrada o ha sido eliminada.");
            }

            var campusExiste = await context.Campus.AnyAsync(c => c.Id == facultadDto.IdCampus && !c.IsDeleted);
            if (!campusExiste)
            {
                return BadRequest($"El campus con ID '{facultadDto.IdCampus}' no existe o ha sido eliminado.");
            }

            var facultadDuplicada = await context.Facultad.AnyAsync(f =>
                f.Nombre.ToLower() == facultadDto.Nombre.ToLower() &&
                f.IdCampus == facultadDto.IdCampus &&
                f.Id != facultadToUpdate.Id &&
                !f.IsDeleted);

            if (facultadDuplicada)
            {
                return BadRequest($"Ya existe otra facultad con el nombre '{facultadDto.Nombre}' en este campus.");
            }

            facultadToUpdate.Nombre = facultadDto.Nombre;
            facultadToUpdate.IdCampus = facultadDto.IdCampus;

            context.Entry(facultadToUpdate).State = EntityState.Modified;
            context.Entry(facultadToUpdate).Property(f => f.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FacultadExists(facultadToUpdate.Id))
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

        // PUT: api/Facultad/restore/5
        [HttpPut("restore/{id}")]
        public async Task<IActionResult> RestoreFacultad(int id)
        {
            var facultad = await context.Facultad.FindAsync(id);

            if (facultad == null || !facultad.IsDeleted)
            {
                return NotFound("Facultad no encontrada o no ha sido eliminada.");
            }

            facultad.IsDeleted = false;
            context.Entry(facultad).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/Facultad/restore/nombre/nombre_facultad
        [HttpPut("restore/nombre/{nombre}")]
        public async Task<IActionResult> RestoreFacultadPorNombre(string nombre)
        {
            var facultad = await context.Facultad.FirstOrDefaultAsync(f => f.Nombre.ToLower() == nombre.ToLower());

            if (facultad == null || !facultad.IsDeleted)
            {
                return NotFound("Facultad no encontrada o no ha sido eliminada.");
            }

            facultad.IsDeleted = false;
            context.Entry(facultad).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Facultad/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFacultad(int id)
        {
            var facultad = await context.Facultad.FindAsync(id);
            if (facultad == null || facultad.IsDeleted)
            {
                return NotFound("Facultad no encontrada o ya ha sido eliminada.");
            }

            // Se marca el registro como eliminado.
            facultad.IsDeleted = true;
            context.Entry(facultad).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Facultad/nombre/nombre_facultad (Soft Delete)
        [HttpDelete("nombre/{nombre}")]
        public async Task<IActionResult> DeleteFacultadPorNombre(string nombre)
        {
            var facultad = await context.Facultad.FirstOrDefaultAsync(f => f.Nombre.ToLower() == nombre.ToLower() && !f.IsDeleted);
            if (facultad == null)
            {
                return NotFound("Facultad no encontrada o ya ha sido eliminada.");
            }

            facultad.IsDeleted = true;
            context.Entry(facultad).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool FacultadExists(int id)
        {
            // Se verifica la existencia y que no esté eliminada.
            return context.Facultad.Any(e => e.Id == id && !e.IsDeleted);
        }

        public class FacultadDto
        {
            [Required(ErrorMessage = "El nombre de la facultad es obligatorio.")]
            [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
            public string Nombre { get; set; } = string.Empty;

            [Required(ErrorMessage = "Debe especificarse el campus asociado.")]
            public int IdCampus { get; set; }
        }
    }
}
