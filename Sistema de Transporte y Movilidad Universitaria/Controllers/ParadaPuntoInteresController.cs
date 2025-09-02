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
    public class ParadaPuntoInteresController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ParadaPuntoInteresController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/ParadaPuntoInteres
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ParadaPuntoInteres>>> GetParadasPuntoInteres()
        {
            return Ok(await context.ParadaPuntoInteres.ToListAsync());
        }

        // GET: api/ParadaPuntoInteres/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ParadaPuntoInteres>> GetParadaPuntoInteres(int id)
        {
            var paradaPuntoInteres = await context.ParadaPuntoInteres.FindAsync(id);

            if (paradaPuntoInteres == null)
            {
                return NotFound("Asignación de parada a punto de interés no encontrada.");
            }

            return Ok(paradaPuntoInteres);
        }

        // POST: api/ParadaPuntoInteres
        [HttpPost]
        public async Task<ActionResult<ParadaPuntoInteres>> PostParadaPuntoInteres([FromBody] ParadaPuntoInteres paradaPuntoInteres)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var paradaExiste = await context.Parada.AnyAsync(p => p.Id == paradaPuntoInteres.IdParada);
            if (!paradaExiste)
            {
                return BadRequest($"La parada con ID '{paradaPuntoInteres.IdParada}' no existe.");
            }

            var puntoInteresExiste = await context.PuntoInteres.AnyAsync(pi => pi.Id == paradaPuntoInteres.IdPuntoInteres);
            if (!puntoInteresExiste)
            {
                return BadRequest($"El punto de interés con ID '{paradaPuntoInteres.IdPuntoInteres}' no existe.");
            }

            var asignacionExiste = await context.ParadaPuntoInteres.AnyAsync(ppi =>
                ppi.IdParada == paradaPuntoInteres.IdParada && ppi.IdPuntoInteres == paradaPuntoInteres.IdPuntoInteres);
            if (asignacionExiste)
            {
                return BadRequest("Esta asignación ya existe para esta parada y punto de interés.");
            }

            context.ParadaPuntoInteres.Add(paradaPuntoInteres);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetParadaPuntoInteres", new { id = paradaPuntoInteres.Id }, paradaPuntoInteres);
        }

        // PUT: api/ParadaPuntoInteres/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutParadaPuntoInteres(int id, [FromBody] ParadaPuntoInteres paradaPuntoInteres)
        {
            if (id != paradaPuntoInteres.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var asignacionToUpdate = await context.ParadaPuntoInteres.FindAsync(id);
            if (asignacionToUpdate == null)
            {
                return NotFound("Asignación de parada a punto de interés no encontrada.");
            }

            if (asignacionToUpdate.IdParada != paradaPuntoInteres.IdParada)
            {
                var paradaExiste = await context.Parada.AnyAsync(p => p.Id == paradaPuntoInteres.IdParada);
                if (!paradaExiste)
                {
                    return BadRequest($"La parada con ID '{paradaPuntoInteres.IdParada}' no existe.");
                }
            }

            if (asignacionToUpdate.IdPuntoInteres != paradaPuntoInteres.IdPuntoInteres)
            {
                var puntoInteresExiste = await context.PuntoInteres.AnyAsync(pi => pi.Id == paradaPuntoInteres.IdPuntoInteres);
                if (!puntoInteresExiste)
                {
                    return BadRequest($"El punto de interés con ID '{paradaPuntoInteres.IdPuntoInteres}' no existe.");
                }
            }

            var asignacionDuplicada = await context.ParadaPuntoInteres.AnyAsync(ppi =>
                ppi.IdParada == paradaPuntoInteres.IdParada &&
                ppi.IdPuntoInteres == paradaPuntoInteres.IdPuntoInteres &&
                ppi.Id != id);

            if (asignacionDuplicada)
            {
                return BadRequest("Esta asignación de parada a punto de interés ya existe.");
            }

            context.Entry(asignacionToUpdate).CurrentValues.SetValues(paradaPuntoInteres);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.ParadaPuntoInteres.AnyAsync(e => e.Id == id))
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
