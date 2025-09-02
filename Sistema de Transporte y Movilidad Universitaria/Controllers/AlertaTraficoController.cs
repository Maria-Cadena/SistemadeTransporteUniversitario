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
    public class AlertaTraficoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public AlertaTraficoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/AlertaTrafico
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AlertaTrafico>>> GetAlertasTrafico()
        {
            return Ok(await context.AlertaTrafico.ToListAsync());
        }

        // GET: api/AlertaTrafico/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AlertaTrafico>> GetAlertaTrafico(long id)
        {
            var alertaTrafico = await context.AlertaTrafico.FindAsync(id);

            if (alertaTrafico == null)
            {
                return NotFound("Alerta de tráfico no encontrada.");
            }

            return Ok(alertaTrafico);
        }

        // POST: api/AlertaTrafico
        [HttpPost]
        public async Task<ActionResult<AlertaTrafico>> PostAlertaTrafico([FromBody] AlertaTrafico alertaTrafico)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var eventoExiste = await context.EventoTrafico.AnyAsync(et => et.Id == alertaTrafico.IdEvento);
            if (!eventoExiste)
            {
                return BadRequest($"El evento de tráfico con ID '{alertaTrafico.IdEvento}' no existe.");
            }

            context.AlertaTrafico.Add(alertaTrafico);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetAlertaTrafico", new { id = alertaTrafico.Id }, alertaTrafico);
        }

        // PUT: api/AlertaTrafico/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAlertaTrafico(long id, [FromBody] AlertaTrafico alertaTrafico)
        {
            if (id != alertaTrafico.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var alertaToUpdate = await context.AlertaTrafico.FindAsync(id);
            if (alertaToUpdate == null)
            {
                return NotFound("Alerta de tráfico no encontrada.");
            }

            if (alertaToUpdate.IdEvento != alertaTrafico.IdEvento)
            {
                var eventoExiste = await context.EventoTrafico.AnyAsync(et => et.Id == alertaTrafico.IdEvento);
                if (!eventoExiste)
                {
                    return BadRequest($"El evento de tráfico con ID '{alertaTrafico.IdEvento}' no existe.");
                }
            }

            context.Entry(alertaToUpdate).CurrentValues.SetValues(alertaTrafico);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.AlertaTrafico.AnyAsync(e => e.Id == id))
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
