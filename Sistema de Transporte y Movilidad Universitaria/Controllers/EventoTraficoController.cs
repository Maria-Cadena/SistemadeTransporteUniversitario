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
    public class EventoTraficoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public EventoTraficoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/EventoTrafico
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventoTrafico>>> GetEventosTrafico()
        {
            return Ok(await context.EventoTrafico.ToListAsync());
        }

        // GET: api/EventoTrafico/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EventoTrafico>> GetEventoTrafico(long id)
        {
            var eventoTrafico = await context.EventoTrafico.FindAsync(id);

            if (eventoTrafico == null)
            {
                return NotFound("Evento de tráfico no encontrado.");
            }

            return Ok(eventoTrafico);
        }

        // POST: api/EventoTrafico
        [HttpPost]
        public async Task<ActionResult<EventoTrafico>> PostEventoTrafico([FromBody] EventoTrafico eventoTrafico)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == eventoTrafico.IdRuta);
            if (!rutaExiste)
            {
                return BadRequest($"La ruta con ID '{eventoTrafico.IdRuta}' no existe.");
            }

            context.EventoTrafico.Add(eventoTrafico);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetEventoTrafico", new { id = eventoTrafico.Id }, eventoTrafico);
        }

        // PUT: api/EventoTrafico/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEventoTrafico(long id, [FromBody] EventoTrafico eventoTrafico)
        {
            if (id != eventoTrafico.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var eventoToUpdate = await context.EventoTrafico.FindAsync(id);
            if (eventoToUpdate == null)
            {
                return NotFound("Evento de tráfico no encontrado.");
            }

            if (eventoToUpdate.IdRuta != eventoTrafico.IdRuta)
            {
                var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == eventoTrafico.IdRuta);
                if (!rutaExiste)
                {
                    return BadRequest($"La ruta con ID '{eventoTrafico.IdRuta}' no existe.");
                }
            }

            context.Entry(eventoToUpdate).CurrentValues.SetValues(eventoTrafico);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.EventoTrafico.AnyAsync(e => e.Id == id))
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
