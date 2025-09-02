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
    public class UbicacionController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public UbicacionController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Ubicacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ubicacion>>> GetUbicaciones()
        {
            return Ok(await context.Ubicacion.Where(u => !u.IsDeleted).ToListAsync());
        }

        // GET: api/Ubicacion/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Ubicacion>>> GetAllUbicaciones()
        {
            return Ok(await context.Ubicacion.ToListAsync());
        }

        // GET: api/Ubicacion/deleted
        [HttpGet("deleted")]
        public async Task<ActionResult<IEnumerable<Ubicacion>>> GetDeletedUbicaciones()
        {
            return Ok(await context.Ubicacion.Where(u => u.IsDeleted).ToListAsync());
        }

        // GET: api/Ubicacion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ubicacion>> GetUbicacion(long id)
        {
            var ubicacion = await context.Ubicacion.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);

            if (ubicacion == null)
            {
                return NotFound("Ubicación no encontrada o ha sido eliminada.");
            }

            return Ok(ubicacion);
        }

        // GET: api/Ubicacion/all/5
        [HttpGet("all/{id}")]
        public async Task<ActionResult<Ubicacion>> GetUbicacionAll(long id)
        {
            var ubicacion = await context.Ubicacion.FindAsync(id);

            if (ubicacion == null)
            {
                return NotFound("Ubicación no encontrada.");
            }

            return Ok(ubicacion);
        }

        // GET: api/Ubicacion/nombre/nombre_ubicacion
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<Ubicacion>> GetUbicacionPorNombre(string nombre)
        {
            var ubicacion = await context.Ubicacion.FirstOrDefaultAsync(u => u.Nombre.ToLower() == nombre.ToLower() && !u.IsDeleted);

            if (ubicacion == null)
            {
                return NotFound("Ubicación no encontrada o ha sido eliminada.");
            }

            return Ok(ubicacion);
        }

        // GET: api/Ubicacion/coordenadas/latitud/longitud
        [HttpGet("coordenadas/{latitud}/{longitud}")]
        public async Task<ActionResult<Ubicacion>> GetUbicacionPorCoordenadas(decimal latitud, decimal longitud)
        {
            var ubicacion = await context.Ubicacion.FirstOrDefaultAsync(u =>
                u.Latitud == latitud &&
                u.Longitud == longitud &&
                !u.IsDeleted);

            if (ubicacion == null)
            {
                return NotFound("Ubicación no encontrada o ha sido eliminada.");
            }

            return Ok(ubicacion);
        }

        // POST: api/Ubicacion
        [HttpPost]
        public async Task<ActionResult<Ubicacion>> PostUbicacion([FromBody] Ubicacion ubicacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (ubicacion.IdCalle.HasValue && !await context.Calle.AnyAsync(c => c.Id == ubicacion.IdCalle && !c.IsDeleted))
            {
                return BadRequest($"La calle con ID '{ubicacion.IdCalle}' no existe o ha sido eliminada.");
            }

            if (ubicacion.IdBarrio.HasValue && !await context.Barrio.AnyAsync(b => b.Id == ubicacion.IdBarrio && !b.IsDeleted))
            {
                return BadRequest($"El barrio con ID '{ubicacion.IdBarrio}' no existe o ha sido eliminado.");
            }

            if (ubicacion.IdTipoUbicacion.HasValue && !await context.TipoUbicacion.AnyAsync(tu => tu.Id == ubicacion.IdTipoUbicacion && !tu.IsDeleted))
            {
                return BadRequest($"El tipo de ubicación con ID '{ubicacion.IdTipoUbicacion}' no existe o ha sido eliminado.");
            }

            var ubicacionExistente = await context.Ubicacion.FirstOrDefaultAsync(u =>
                (u.Latitud == ubicacion.Latitud && u.Longitud == ubicacion.Longitud) ||
                u.Nombre.ToLower() == ubicacion.Nombre.ToLower());

            if (ubicacionExistente != null)
            {
                if (ubicacionExistente.IsDeleted)
                {
                    ubicacionExistente.IsDeleted = false;
                    ubicacionExistente.Nombre = ubicacion.Nombre;
                    ubicacionExistente.Latitud = ubicacion.Latitud;
                    ubicacionExistente.Longitud = ubicacion.Longitud;
                    ubicacionExistente.IdCalle = ubicacion.IdCalle;
                    ubicacionExistente.IdBarrio = ubicacion.IdBarrio;
                    ubicacionExistente.IdTipoUbicacion = ubicacion.IdTipoUbicacion;
                    context.Entry(ubicacionExistente).State = EntityState.Modified;
                    await context.SaveChangesAsync();
                    return Ok(ubicacionExistente);
                }
                else
                {
                    return BadRequest("Ya existe una ubicación con las mismas coordenadas o nombre.");
                }
            }

            ubicacion.IsDeleted = false;
            ubicacion.Id = 0; // Asegura que el ID se genere en la base de datos
            context.Ubicacion.Add(ubicacion);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetUbicacion", new { id = ubicacion.Id }, ubicacion);
        }

        // PUT: api/Ubicacion/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUbicacion(long id, [FromBody] Ubicacion ubicacion)
        {
            if (id != ubicacion.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ubicacionToUpdate = await context.Ubicacion.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
            if (ubicacionToUpdate == null)
            {
                return NotFound("Ubicación no encontrada o ha sido eliminada.");
            }

            if (ubicacion.IdCalle.HasValue && !await context.Calle.AnyAsync(c => c.Id == ubicacion.IdCalle && !c.IsDeleted))
            {
                return BadRequest($"La calle con ID '{ubicacion.IdCalle}' no existe o ha sido eliminada.");
            }

            if (ubicacion.IdBarrio.HasValue && !await context.Barrio.AnyAsync(b => b.Id == ubicacion.IdBarrio && !b.IsDeleted))
            {
                return BadRequest($"El barrio con ID '{ubicacion.IdBarrio}' no existe o ha sido eliminado.");
            }

            if (ubicacion.IdTipoUbicacion.HasValue && !await context.TipoUbicacion.AnyAsync(tu => tu.Id == ubicacion.IdTipoUbicacion && !tu.IsDeleted))
            {
                return BadRequest($"El tipo de ubicación con ID '{ubicacion.IdTipoUbicacion}' no existe o ha sido eliminado.");
            }

            // Validación de duplicados por coordenadas para la actualización.
            var ubicacionDuplicada = await context.Ubicacion.AnyAsync(u =>
                (u.Latitud == ubicacion.Latitud && u.Longitud == ubicacion.Longitud && u.Id != id) ||
                (u.Nombre.ToLower() == ubicacion.Nombre.ToLower() && u.Id != id) &&
                !u.IsDeleted);

            if (ubicacionDuplicada)
            {
                return BadRequest("Ya existe otra ubicación con las mismas coordenadas o nombre.");
            }

            context.Entry(ubicacionToUpdate).CurrentValues.SetValues(ubicacion);
            context.Entry(ubicacionToUpdate).Property(u => u.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UbicacionExists(id))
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

        // PUT: api/Ubicacion/nombre/{nombre}
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutUbicacionPorNombre(string nombre, [FromBody] Ubicacion ubicacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ubicacionToUpdate = await context.Ubicacion.FirstOrDefaultAsync(u => u.Nombre.ToLower() == nombre.ToLower() && !u.IsDeleted);
            if (ubicacionToUpdate == null)
            {
                return NotFound("Ubicación no encontrada o ha sido eliminada.");
            }

            if (ubicacion.IdCalle.HasValue && !await context.Calle.AnyAsync(c => c.Id == ubicacion.IdCalle && !c.IsDeleted))
            {
                return BadRequest($"La calle con ID '{ubicacion.IdCalle}' no existe o ha sido eliminada.");
            }

            if (ubicacion.IdBarrio.HasValue && !await context.Barrio.AnyAsync(b => b.Id == ubicacion.IdBarrio && !b.IsDeleted))
            {
                return BadRequest($"El barrio con ID '{ubicacion.IdBarrio}' no existe o ha sido eliminado.");
            }

            if (ubicacion.IdTipoUbicacion.HasValue && !await context.TipoUbicacion.AnyAsync(tu => tu.Id == ubicacion.IdTipoUbicacion && !tu.IsDeleted))
            {
                return BadRequest($"El tipo de ubicación con ID '{ubicacion.IdTipoUbicacion}' no existe o ha sido eliminado.");
            }

            // Validación de duplicados para la actualización, excluyendo la ubicación actual.
            var ubicacionDuplicada = await context.Ubicacion.AnyAsync(u =>
                u.Id != ubicacionToUpdate.Id &&
                (u.Latitud == ubicacion.Latitud && u.Longitud == ubicacion.Longitud) ||
                u.Nombre.ToLower() == ubicacion.Nombre.ToLower() &&
                !u.IsDeleted);

            if (ubicacionDuplicada)
            {
                return BadRequest("Ya existe otra ubicación con las mismas coordenadas o nombre.");
            }

            context.Entry(ubicacionToUpdate).CurrentValues.SetValues(ubicacion);
            context.Entry(ubicacionToUpdate).Property(u => u.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UbicacionExists(ubicacionToUpdate.Id))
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

        // PUT: api/Ubicacion/restore/{id}
        [HttpPut("restore/{id}")]
        public async Task<IActionResult> RestoreUbicacion(long id)
        {
            var ubicacion = await context.Ubicacion.FindAsync(id);

            if (ubicacion == null || !ubicacion.IsDeleted)
            {
                return NotFound("Ubicación no encontrada o no ha sido eliminada.");
            }

            ubicacion.IsDeleted = false;
            context.Entry(ubicacion).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/Ubicacion/restore/nombre/{nombre}
        [HttpPut("restore/nombre/{nombre}")]
        public async Task<IActionResult> RestoreUbicacionPorNombre(string nombre)
        {
            var ubicacion = await context.Ubicacion.FirstOrDefaultAsync(u => u.Nombre.ToLower() == nombre.ToLower());

            if (ubicacion == null || !ubicacion.IsDeleted)
            {
                return NotFound("Ubicación no encontrada o no ha sido eliminada.");
            }

            ubicacion.IsDeleted = false;
            context.Entry(ubicacion).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Ubicacion/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUbicacion(long id)
        {
            var ubicacion = await context.Ubicacion.FindAsync(id);
            if (ubicacion == null || ubicacion.IsDeleted)
            {
                return NotFound("Ubicación no encontrada o ya ha sido eliminada.");
            }

            ubicacion.IsDeleted = true;
            context.Entry(ubicacion).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool UbicacionExists(long id)
        {
            return context.Ubicacion.Any(e => e.Id == id && !e.IsDeleted);
        }
    }
}
