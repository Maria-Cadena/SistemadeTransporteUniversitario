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
    public class ParadaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ParadaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Parada
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Parada>>> GetParadas()
        {
            return Ok(await context.Parada.ToListAsync());
        }

        // GET: api/Parada/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Parada>> GetParada(int id)
        {
            var parada = await context.Parada.FindAsync(id);

            if (parada == null)
            {
                return NotFound("Parada no encontrada.");
            }

            return Ok(parada);
        }
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetTotalParadas()
        {
            // Cuenta todas las paradas
            return await context.Parada.CountAsync();
        }
        // POST: api/Parada
        [HttpPost]
        public async Task<ActionResult<Parada>> PostParada([FromBody] Parada parada)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.Parada.AnyAsync(p => p.Nombre.ToLower() == parada.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe una parada con el mismo nombre.");
            }

            if (parada.IdTipoParada.HasValue)
            {
                var tipoParadaExiste = await context.TipoParada.AnyAsync(tp => tp.Id == parada.IdTipoParada.Value);
                if (!tipoParadaExiste)
                {
                    return BadRequest($"El tipo de parada con ID '{parada.IdTipoParada.Value}' no existe.");
                }
            }

            context.Parada.Add(parada);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetParada", new { id = parada.Id }, parada);
        }

        // PUT: api/Parada/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutParada(int id, [FromBody] Parada parada)
        {
            if (id != parada.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var paradaToUpdate = await context.Parada.FindAsync(id);
            if (paradaToUpdate == null)
            {
                return NotFound("Parada no encontrada.");
            }

            var nombreDuplicado = await context.Parada.AnyAsync(p =>
                p.Nombre.ToLower() == parada.Nombre.ToLower() && p.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otra parada con el mismo nombre.");
            }

            if (paradaToUpdate.IdTipoParada != parada.IdTipoParada)
            {
                if (parada.IdTipoParada.HasValue)
                {
                    var tipoParadaExiste = await context.TipoParada.AnyAsync(tp => tp.Id == parada.IdTipoParada.Value);
                    if (!tipoParadaExiste)
                    {
                        return BadRequest($"El tipo de parada con ID '{parada.IdTipoParada.Value}' no existe.");
                    }
                }
            }

            context.Entry(paradaToUpdate).CurrentValues.SetValues(parada);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Parada.AnyAsync(e => e.Id == id))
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

    }
}
