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
    public class ZonaGeograficaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ZonaGeograficaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/ZonaGeografica (Solo activos)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ZonaGeografica>>> GetZonasGeograficas()
        {
            // Solo devuelve las zonas geográficas que no están eliminadas.
            return Ok(await context.ZonaGeografica.Where(z => !z.IsDeleted).ToListAsync());
        }

        // GET: api/ZonaGeografica/all (Todos, incluyendo borrados)
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<ZonaGeografica>>> GetAllZonasGeograficas()
        {
            return Ok(await context.ZonaGeografica.ToListAsync());
        }

        // GET: api/ZonaGeografica/deleted (Solo borrados)
        [HttpGet("deleted")]
        public async Task<ActionResult<IEnumerable<ZonaGeografica>>> GetDeletedZonasGeograficas()
        {
            return Ok(await context.ZonaGeografica.Where(z => z.IsDeleted).ToListAsync());
        }

        // GET: api/ZonaGeografica/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ZonaGeografica>> GetZonaGeografica(int id)
        {
            var zonaGeografica = await context.ZonaGeografica.FirstOrDefaultAsync(z => z.Id == id && !z.IsDeleted);

            // Verifica si la zona geográfica existe y no está eliminada.
            if (zonaGeografica == null)
            {
                return NotFound("Zona geográfica no encontrada o ha sido eliminada.");
            }

            return Ok(zonaGeografica);
        }

        // GET: api/ZonaGeografica/all/5
        [HttpGet("all/{id}")]
        public async Task<ActionResult<ZonaGeografica>> GetZonaGeograficaAll(int id)
        {
            var zonaGeografica = await context.ZonaGeografica.FindAsync(id);

            if (zonaGeografica == null)
            {
                return NotFound("Zona geográfica no encontrada.");
            }

            return Ok(zonaGeografica);
        }

        // GET: api/ZonaGeografica/nombre/NombreZona
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<ZonaGeografica>> GetZonaGeograficaPorNombre(string nombre)
        {
            var zonaGeografica = await context.ZonaGeografica.FirstOrDefaultAsync(z => z.Nombre.ToLower() == nombre.ToLower() && !z.IsDeleted);

            if (zonaGeografica == null)
            {
                return NotFound($"Zona geográfica '{nombre}' no encontrada o ha sido eliminada.");
            }

            return Ok(zonaGeografica);
        }

        // GET: api/ZonaGeografica/nombre/all/NombreZona
        [HttpGet("nombre/all/{nombre}")]
        public async Task<ActionResult<ZonaGeografica>> GetZonaGeograficaPorNombreAll(string nombre)
        {
            var zonaGeografica = await context.ZonaGeografica.FirstOrDefaultAsync(z => z.Nombre.ToLower() == nombre.ToLower());

            if (zonaGeografica == null)
            {
                return NotFound($"Zona geográfica '{nombre}' no encontrada.");
            }

            return Ok(zonaGeografica);
        }

        // POST: api/ZonaGeografica
        [HttpPost]
        public async Task<ActionResult<ZonaGeografica>> PostZonaGeografica([FromBody] ZonaGeografica zonaGeografica)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validación de unicidad por nombre.
            var zonaExiste = await context.ZonaGeografica.AnyAsync(z =>
                z.Nombre.ToLower() == zonaGeografica.Nombre.ToLower() &&
                !z.IsDeleted);

            if (zonaExiste)
            {
                return BadRequest($"Ya existe una zona geográfica activa llamada '{zonaGeografica.Nombre}'.");
            }

            // Se asegura que el ID sea generado por la base de datos y se inicializa IsDeleted.
            zonaGeografica.Id = 0;
            zonaGeografica.IsDeleted = false;

            context.ZonaGeografica.Add(zonaGeografica);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetZonaGeografica", new { id = zonaGeografica.Id }, zonaGeografica);
        }

        // PUT: api/ZonaGeografica/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutZonaGeografica(int id, [FromBody] ZonaGeografica zonaGeografica)
        {
            if (id != zonaGeografica.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var zonaToUpdate = await context.ZonaGeografica.FirstOrDefaultAsync(z => z.Id == id && !z.IsDeleted);
            if (zonaToUpdate == null)
            {
                return NotFound("Zona geográfica no encontrada o ha sido eliminada.");
            }

            // Validación de duplicados para la actualización.
            var zonaDuplicada = await context.ZonaGeografica.AnyAsync(z =>
                z.Nombre.ToLower() == zonaGeografica.Nombre.ToLower() &&
                z.Id != id &&
                !z.IsDeleted);

            if (zonaDuplicada)
            {
                return BadRequest($"Ya existe otra zona geográfica activa con el nombre '{zonaGeografica.Nombre}'.");
            }

            zonaToUpdate.Nombre = zonaGeografica.Nombre;
            zonaToUpdate.Descripcion = zonaGeografica.Descripcion;

            context.Entry(zonaToUpdate).State = EntityState.Modified;
            context.Entry(zonaToUpdate).Property(z => z.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ZonaGeograficaExists(id))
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

        // PUT: api/ZonaGeografica/nombre/NombreZona
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutZonaGeograficaPorNombre(string nombre, [FromBody] ZonaGeografica zonaGeografica)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var zonaToUpdate = await context.ZonaGeografica.FirstOrDefaultAsync(z => z.Nombre.ToLower() == nombre.ToLower() && !z.IsDeleted);
            if (zonaToUpdate == null)
            {
                return NotFound($"Zona geográfica '{nombre}' no encontrada o ha sido eliminada.");
            }

            var zonaDuplicada = await context.ZonaGeografica.AnyAsync(z =>
                z.Nombre.ToLower() == zonaGeografica.Nombre.ToLower() &&
                z.Id != zonaToUpdate.Id &&
                !z.IsDeleted);

            if (zonaDuplicada)
            {
                return BadRequest($"Ya existe otra zona geográfica activa con el nombre '{zonaGeografica.Nombre}'.");
            }

            zonaToUpdate.Nombre = zonaGeografica.Nombre;
            zonaToUpdate.Descripcion = zonaGeografica.Descripcion;

            context.Entry(zonaToUpdate).State = EntityState.Modified;
            context.Entry(zonaToUpdate).Property(z => z.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ZonaGeograficaExists(zonaToUpdate.Id))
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

        // DELETE: api/ZonaGeografica/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteZonaGeografica(int id)
        {
            var zonaGeografica = await context.ZonaGeografica.FirstOrDefaultAsync(z => z.Id == id && !z.IsDeleted);
            if (zonaGeografica == null)
            {
                return NotFound("Zona geográfica no encontrada o ya ha sido eliminada.");
            }

            // Se marca el registro como eliminado.
            zonaGeografica.IsDeleted = true;
            context.Entry(zonaGeografica).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool ZonaGeograficaExists(int id)
        {
            return context.ZonaGeografica.Any(e => e.Id == id && !e.IsDeleted);
        }
    }
}
