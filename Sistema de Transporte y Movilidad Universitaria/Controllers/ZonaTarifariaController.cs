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
    public class ZonaTarifariaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ZonaTarifariaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/ZonaTarifaria
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ZonaTarifaria>>> GetZonasTarifarias()
        {
            // Devuelve solo las zonas que no han sido borradas lógicamente.
            return Ok(await context.ZonaTarifaria.Where(zt => !zt.IsDeleted).ToListAsync());
        }

        // GET: api/ZonaTarifaria/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<ZonaTarifaria>>> GetZonasTarifariasAll()
        {
            // Devuelve todas las zonas, incluyendo las que han sido borradas.
            return Ok(await context.ZonaTarifaria.ToListAsync());
        }

        // GET: api/ZonaTarifaria/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ZonaTarifaria>> GetZonaTarifaria(int id)
        {
            var zonaTarifaria = await context.ZonaTarifaria.FirstOrDefaultAsync(zt => zt.Id == id && !zt.IsDeleted);

            if (zonaTarifaria == null)
            {
                return NotFound("Zona tarifaria no encontrada o ha sido eliminada.");
            }

            return Ok(zonaTarifaria);
        }

        // POST: api/ZonaTarifaria
        [HttpPost]
        public async Task<ActionResult<ZonaTarifaria>> PostZonaTarifaria([FromBody] ZonaTarifaria zonaTarifaria)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.ZonaTarifaria.AnyAsync(zt => zt.Nombre.ToLower() == zonaTarifaria.Nombre.ToLower() && !zt.IsDeleted);
            if (nombreExiste)
            {
                return BadRequest("Ya existe una zona tarifaria activa con el mismo nombre.");
            }

            zonaTarifaria.IsDeleted = false; // Asegurar que el nuevo registro no esté marcado como borrado
            context.ZonaTarifaria.Add(zonaTarifaria);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetZonaTarifaria", new { id = zonaTarifaria.Id }, zonaTarifaria);
        }

        // PUT: api/ZonaTarifaria/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutZonaTarifaria(int id, [FromBody] ZonaTarifaria zonaTarifaria)
        {
            if (id != zonaTarifaria.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var zonaTarifariaToUpdate = await context.ZonaTarifaria.FirstOrDefaultAsync(zt => zt.Id == id && !zt.IsDeleted);
            if (zonaTarifariaToUpdate == null)
            {
                return NotFound("Zona tarifaria no encontrada o ha sido eliminada.");
            }

            var nombreDuplicado = await context.ZonaTarifaria.AnyAsync(zt =>
                zt.Nombre.ToLower() == zonaTarifaria.Nombre.ToLower() && zt.Id != id && !zt.IsDeleted);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otra zona tarifaria activa con el mismo nombre.");
            }

            zonaTarifariaToUpdate.Nombre = zonaTarifaria.Nombre;
            zonaTarifariaToUpdate.Descripcion = zonaTarifaria.Descripcion;

            context.Entry(zonaTarifariaToUpdate).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.ZonaTarifaria.AnyAsync(e => e.Id == id))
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

        // DELETE: api/ZonaTarifaria/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteZonaTarifaria(int id)
        {
            var zonaTarifaria = await context.ZonaTarifaria.FindAsync(id);
            if (zonaTarifaria == null)
            {
                return NotFound("Zona tarifaria no encontrada.");
            }
            if (zonaTarifaria.IsDeleted)
            {
                return BadRequest("La zona tarifaria ya ha sido eliminada lógicamente.");
            }

            zonaTarifaria.IsDeleted = true;
            context.Entry(zonaTarifaria).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/ZonaTarifaria/restore/5
        [HttpPut("restore/{id}")]
        public async Task<IActionResult> RestoreZonaTarifaria(int id)
        {
            var zonaTarifaria = await context.ZonaTarifaria.FindAsync(id);
            if (zonaTarifaria == null)
            {
                return NotFound("Zona tarifaria no encontrada.");
            }
            if (!zonaTarifaria.IsDeleted)
            {
                return BadRequest("La zona tarifaria no está eliminada, no se puede restaurar.");
            }

            zonaTarifaria.IsDeleted = false;
            context.Entry(zonaTarifaria).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

    }
}
