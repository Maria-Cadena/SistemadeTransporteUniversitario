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
    public class RutaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RutaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Ruta
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ruta>>> GetRutas(bool incluirInactivas = false)
        {
            var query = context.Ruta.AsQueryable();
            if (!incluirInactivas)
            {
                query = query.Where(r => r.EsActiva);
            }
            return Ok(await query.ToListAsync());
        }

        // GET: api/Ruta/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ruta>> GetRuta(int id)
        {
            var ruta = await context.Ruta.FindAsync(id);

            if (ruta == null || !ruta.EsActiva)
            {
                return NotFound("Ruta no encontrada o inactiva.");
            }

            return Ok(ruta);
        }
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetTotalRutas()
        {
            // Cuenta solo las rutas activas
            return await context.Ruta.CountAsync(r => r.EsActiva);
        }


        // POST: api/Ruta
        [HttpPost]
        public async Task<ActionResult<Ruta>> PostRuta([FromBody] Ruta ruta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.Ruta.AnyAsync(r => r.Nombre.ToLower() == ruta.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe una ruta con el mismo nombre.");
            }

            if (ruta.IdZonaTarifa.HasValue)
            {
                var zonaTarifariaExiste = await context.ZonaTarifaria.AnyAsync(zt => zt.Id == ruta.IdZonaTarifa.Value);
                if (!zonaTarifariaExiste)
                {
                    return BadRequest($"La zona tarifaria con ID '{ruta.IdZonaTarifa.Value}' no existe.");
                }
            }

            context.Ruta.Add(ruta);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRuta", new { id = ruta.Id }, ruta);
        }

        // PUT: api/Ruta/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRuta(int id, [FromBody] Ruta ruta)
        {
            if (id != ruta.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var rutaToUpdate = await context.Ruta.FindAsync(id);
            if (rutaToUpdate == null)
            {
                return NotFound("Ruta no encontrada.");
            }

            var nombreDuplicado = await context.Ruta.AnyAsync(r =>
                r.Nombre.ToLower() == ruta.Nombre.ToLower() && r.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otra ruta con el mismo nombre.");
            }

            if (rutaToUpdate.IdZonaTarifa != ruta.IdZonaTarifa)
            {
                if (ruta.IdZonaTarifa.HasValue)
                {
                    var zonaTarifariaExiste = await context.ZonaTarifaria.AnyAsync(zt => zt.Id == ruta.IdZonaTarifa.Value);
                    if (!zonaTarifariaExiste)
                    {
                        return BadRequest($"La zona tarifaria con ID '{ruta.IdZonaTarifa.Value}' no existe.");
                    }
                }
            }

            context.Entry(rutaToUpdate).CurrentValues.SetValues(ruta);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Ruta.AnyAsync(e => e.Id == id))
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

        // DELETE: api/Ruta/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRuta(int id)
        {
            var ruta = await context.Ruta.FindAsync(id);
            if (ruta == null)
            {
                return NotFound("Ruta no encontrada.");
            }

            // Realiza un borrado lógico actualizando el estado
            ruta.EsActiva = false;
            context.Entry(ruta).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }
    }
}
