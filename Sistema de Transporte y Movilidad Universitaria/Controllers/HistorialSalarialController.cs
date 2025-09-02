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
    public class HistorialSalarialController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public HistorialSalarialController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("contrato/{idContrato}")]
        public async Task<ActionResult<IEnumerable<HistorialSalarial>>> GetHistorialPorContrato(Guid idContrato)
        {
            var historial = await context.HistorialSalarial
                .Where(h => h.IdContrato == idContrato)
                .OrderByDescending(h => h.FechaCambio)
                .ToListAsync();

            if (!historial.Any())
            {
                return NotFound($"No se encontró historial salarial para el contrato con ID '{idContrato}'.");
            }

            return Ok(historial);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HistorialSalarial>> GetHistorialSalarial(long id)
        {
            var historial = await context.HistorialSalarial.FindAsync(id);

            if (historial == null)
            {
                return NotFound("Registro de historial salarial no encontrado.");
            }

            return Ok(historial);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HistorialSalarial>>> GetTodosLosHistoriales()
        {
            return Ok(await context.HistorialSalarial.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<HistorialSalarial>> PostHistorialSalarial([FromBody] HistorialSalarial historialSalarial)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await context.Contrato.AnyAsync(c => c.Id == historialSalarial.IdContrato))
            {
                return BadRequest($"El contrato con ID '{historialSalarial.IdContrato}' no existe.");
            }

            context.HistorialSalarial.Add(historialSalarial);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetHistorialSalarial", new { id = historialSalarial.Id }, historialSalarial);
        }
    }
}
