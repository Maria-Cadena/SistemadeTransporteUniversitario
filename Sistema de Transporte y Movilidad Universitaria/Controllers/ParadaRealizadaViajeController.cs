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
    public class ParadaRealizadaViajeController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ParadaRealizadaViajeController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/ParadaRealizadaViaje
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ParadaRealizadaViaje>>> GetParadasRealizadas()
        {
            return Ok(await context.ParadaRealizadaViaje.ToListAsync());
        }

        // GET: api/ParadaRealizadaViaje/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ParadaRealizadaViaje>> GetParadaRealizada(long id)
        {
            var paradaRealizada = await context.ParadaRealizadaViaje.FindAsync(id);

            if (paradaRealizada == null)
            {
                return NotFound("Parada realizada no encontrada.");
            }

            return Ok(paradaRealizada);
        }

        // GET: api/ParadaRealizadaViaje/viaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("viaje/{idViaje}")]
        public async Task<ActionResult<IEnumerable<ParadaRealizadaViaje>>> GetParadasPorViaje(Guid idViaje)
        {
            var paradas = await context.ParadaRealizadaViaje
                                        .Where(p => p.IdViaje == idViaje)
                                        .OrderBy(p => p.HoraLlegadaReal ?? p.HoraSalidaReal)
                                        .ToListAsync();

            if (!paradas.Any())
            {
                return NotFound($"No se encontraron paradas realizadas para el viaje con ID '{idViaje}'.");
            }

            return Ok(paradas);
        }

        // GET: api/ParadaRealizadaViaje/parada/1
        [HttpGet("parada/{idParada}")]
        public async Task<ActionResult<IEnumerable<ParadaRealizadaViaje>>> GetViajesPorParada(int idParada)
        {
            var viajes = await context.ParadaRealizadaViaje
                                       .Where(p => p.IdParada == idParada)
                                       .ToListAsync();

            if (!viajes.Any())
            {
                return NotFound($"No se encontraron viajes que hayan parado en la parada con ID '{idParada}'.");
            }

            return Ok(viajes);
        }

        // POST: api/ParadaRealizadaViaje
        [HttpPost]
        public async Task<ActionResult<ParadaRealizadaViaje>> PostParadaRealizada([FromBody] ParadaRealizadaViaje paradaRealizada)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var viajeExiste = await context.Viaje.AnyAsync(v => v.Id == paradaRealizada.IdViaje);
            if (!viajeExiste)
            {
                return BadRequest($"El viaje con ID '{paradaRealizada.IdViaje}' no existe.");
            }

            var paradaExiste = await context.Parada.AnyAsync(p => p.Id == paradaRealizada.IdParada);
            if (!paradaExiste)
            {
                return BadRequest($"La parada con ID '{paradaRealizada.IdParada}' no existe.");
            }

            var viaje = await context.Viaje.FindAsync(paradaRealizada.IdViaje);
            if (viaje.EstadoViaje != "en_curso" && viaje.EstadoViaje != "finalizado")
            {
                return BadRequest($"No se puede registrar una parada en un viaje con estado '{viaje.EstadoViaje}'. El viaje debe estar en estado 'en_curso' o 'finalizado'.");
            }

            var paradaYaRegistrada = await context.ParadaRealizadaViaje.AnyAsync(pr =>
                pr.IdViaje == paradaRealizada.IdViaje && pr.IdParada == paradaRealizada.IdParada);

            if (paradaYaRegistrada)
            {
                return BadRequest("Esta parada ya ha sido registrada para este viaje. Use PUT para actualizar los tiempos.");
            }

            context.ParadaRealizadaViaje.Add(paradaRealizada);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetParadaRealizada", new { id = paradaRealizada.Id }, paradaRealizada);
        }

        // PUT: api/ParadaRealizadaViaje/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutParadaRealizada(long id, [FromBody] ParadaRealizadaViaje paradaRealizada)
        {
            if (id != paradaRealizada.Id)
            {
                return BadRequest("El ID de la parada no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var paradaToUpdate = await context.ParadaRealizadaViaje.FindAsync(id);
            if (paradaToUpdate == null)
            {
                return NotFound("Parada realizada no encontrada.");
            }

            // Se actualizan los campos, principalmente los de tiempo
            paradaToUpdate.HoraLlegadaReal = paradaRealizada.HoraLlegadaReal;
            paradaToUpdate.HoraSalidaReal = paradaRealizada.HoraSalidaReal;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.ParadaRealizadaViaje.AnyAsync(e => e.Id == id))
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
