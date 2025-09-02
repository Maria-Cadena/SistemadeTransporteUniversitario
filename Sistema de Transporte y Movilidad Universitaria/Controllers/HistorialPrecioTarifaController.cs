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
    public class HistorialPrecioTarifaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public HistorialPrecioTarifaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("tarifa/{idTarifa}")]
        public async Task<ActionResult<IEnumerable<HistorialPrecioTarifa>>> GetHistorialPorTarifa(int idTarifa)
        {
            var historial = await context.HistorialPrecioTarifa
                .Where(hpt => hpt.IdTarifa == idTarifa)
                .OrderByDescending(hpt => hpt.FechaCambio)
                .ToListAsync();

            if (!historial.Any())
            {
                return NotFound($"No se encontraron registros de historial para la tarifa con ID '{idTarifa}'.");
            }

            return Ok(historial);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HistorialPrecioTarifa>> GetHistorialPrecioTarifa(long id)
        {
            var historial = await context.HistorialPrecioTarifa.FindAsync(id);

            if (historial == null)
            {
                return NotFound("Registro de historial no encontrado.");
            }

            return Ok(historial);
        }

        [HttpPost]
        public async Task<ActionResult<HistorialPrecioTarifa>> PostHistorialPrecioTarifa([FromBody] HistorialPrecioTarifa historialPrecioTarifa)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await context.Tarifa.AnyAsync(t => t.Id == historialPrecioTarifa.IdTarifa))
            {
                return BadRequest($"La tarifa con ID '{historialPrecioTarifa.IdTarifa}' no existe.");
            }

            context.HistorialPrecioTarifa.Add(historialPrecioTarifa);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetHistorialPrecioTarifa", new { id = historialPrecioTarifa.Id }, historialPrecioTarifa);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutHistorialPrecioTarifa(long id, [FromBody] HistorialPrecioTarifa historialPrecioTarifa)
        {
            if (id != historialPrecioTarifa.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var historialToUpdate = await context.HistorialPrecioTarifa.FindAsync(id);
            if (historialToUpdate == null)
            {
                return NotFound("Registro de historial no encontrado.");
            }

            context.Entry(historialToUpdate).CurrentValues.SetValues(historialPrecioTarifa);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HistorialPrecioTarifaExists(id))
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHistorialPrecioTarifa(long id)
        {
            var historial = await context.HistorialPrecioTarifa.FindAsync(id);
            if (historial == null)
            {
                return NotFound("Registro de historial no encontrado.");
            }

            context.HistorialPrecioTarifa.Remove(historial);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool HistorialPrecioTarifaExists(long id)
        {
            return context.HistorialPrecioTarifa.Any(e => e.Id == id);
        }
    }
}
