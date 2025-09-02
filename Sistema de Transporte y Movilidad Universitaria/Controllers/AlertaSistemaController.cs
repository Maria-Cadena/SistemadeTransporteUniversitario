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
    public class AlertaSistemaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public AlertaSistemaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/AlertaSistema
        // Opcional: api/AlertaSistema?leidas=false
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AlertaSistema>>> GetAlertas([FromQuery] bool? leidas = null)
        {
            var alertas = context.AlertaSistema.AsQueryable();

            if (leidas.HasValue)
            {
                alertas = alertas.Where(a => a.EsLeida == leidas.Value);
            }

            return Ok(await alertas.OrderByDescending(a => a.Timestamp).ToListAsync());
        }

        // GET: api/AlertaSistema/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AlertaSistema>> GetAlerta(long id)
        {
            var alerta = await context.AlertaSistema.FindAsync(id);

            if (alerta == null)
            {
                return NotFound("Alerta no encontrada.");
            }

            return Ok(alerta);
        }

        // GET: api/AlertaSistema/viaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("viaje/{idViaje}")]
        public async Task<ActionResult<IEnumerable<AlertaSistema>>> GetAlertasPorViaje(Guid idViaje)
        {
            var alertas = await context.AlertaSistema
                                        .Where(a => a.IdViaje == idViaje)
                                        .OrderByDescending(a => a.Timestamp)
                                        .ToListAsync();

            if (!alertas.Any())
            {
                return NotFound($"No se encontraron alertas para el viaje con ID '{idViaje}'.");
            }

            return Ok(alertas);
        }

        // POST: api/AlertaSistema
        [HttpPost]
        public async Task<ActionResult<AlertaSistema>> PostAlerta([FromBody] AlertaSistema alerta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (alerta.IdViaje.HasValue)
            {
                var viajeExiste = await context.Viaje.AnyAsync(v => v.Id == alerta.IdViaje.Value);
                if (!viajeExiste)
                {
                    return BadRequest($"El viaje con ID '{alerta.IdViaje.Value}' no existe.");
                }
            }

            alerta.Timestamp = DateTime.UtcNow;
            alerta.EsLeida = false;

            context.AlertaSistema.Add(alerta);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetAlerta", new { id = alerta.Id }, alerta);
        }

        // PUT: api/AlertaSistema/5/marcar-leida
        [HttpPut("{id}/marcar-leida")]
        public async Task<IActionResult> MarcarAlertaLeida(long id)
        {
            var alerta = await context.AlertaSistema.FindAsync(id);
            if (alerta == null)
            {
                return NotFound("Alerta no encontrada.");
            }

            alerta.EsLeida = true;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.AlertaSistema.AnyAsync(e => e.Id == id))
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
