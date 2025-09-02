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
    public class EventoParadaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public EventoParadaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/EventoParada
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventoParada>>> GetEventosParada()
        {
            return Ok(await context.EventoParada.ToListAsync());
        }

        // GET: api/EventoParada/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EventoParada>> GetEventoParada(long id)
        {
            var eventoParada = await context.EventoParada.FindAsync(id);

            if (eventoParada == null)
            {
                return NotFound("Evento de parada no encontrado.");
            }

            return Ok(eventoParada);
        }

        // GET: api/EventoParada/parada/10
        [HttpGet("parada/{idParadaViaje}")]
        public async Task<ActionResult<IEnumerable<EventoParada>>> GetEventosPorParada(long idParadaViaje)
        {
            var eventos = await context.EventoParada
                                        .Where(e => e.IdParadaViaje == idParadaViaje)
                                        .ToListAsync();

            if (!eventos.Any())
            {
                return NotFound($"No se encontraron eventos para la parada de viaje con ID '{idParadaViaje}'.");
            }

            return Ok(eventos);
        }

        // POST: api/EventoParada
        [HttpPost]
        public async Task<ActionResult<EventoParada>> PostEventoParada([FromBody] EventoParada eventoParada)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var paradaExiste = await context.ParadaRealizadaViaje.AnyAsync(pr => pr.Id == eventoParada.IdParadaViaje);
            if (!paradaExiste)
            {
                return BadRequest($"La parada de viaje con ID '{eventoParada.IdParadaViaje}' no existe.");
            }

            var eventoYaExiste = await context.EventoParada.AnyAsync(ep =>
                ep.IdParadaViaje == eventoParada.IdParadaViaje &&
                ep.TipoEvento.ToLower() == eventoParada.TipoEvento.ToLower());

            if (eventoYaExiste)
            {
                return BadRequest($"El evento de tipo '{eventoParada.TipoEvento}' ya ha sido registrado para esta parada.");
            }

            context.EventoParada.Add(eventoParada);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetEventoParada", new { id = eventoParada.Id }, eventoParada);
        }

        // PUT: api/EventoParada/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEventoParada(long id, [FromBody] EventoParada eventoParada)
        {
            if (id != eventoParada.Id)
            {
                return BadRequest("El ID del evento no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var eventoToUpdate = await context.EventoParada.FindAsync(id);
            if (eventoToUpdate == null)
            {
                return NotFound("Evento de parada no encontrado.");
            }

            // Solo se permite la actualización de la descripción y se mantiene la inmutabilidad de los campos clave
            eventoToUpdate.Descripcion = eventoParada.Descripcion;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.EventoParada.AnyAsync(e => e.Id == id))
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
