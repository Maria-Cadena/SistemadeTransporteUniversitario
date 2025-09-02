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
    public class LogGPSViajeController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public LogGPSViajeController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/LogGPSViaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("{id}")]
        public async Task<ActionResult<LogGPSViaje>> GetLogGPSViaje(Guid id)
        {
            var log = await context.LogGPSViaje.FindAsync(id);

            if (log == null)
            {
                return NotFound("Registro de GPS no encontrado.");
            }

            return Ok(log);
        }

        // GET: api/LogGPSViaje/viaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("viaje/{idViaje}")]
        public async Task<ActionResult<IEnumerable<LogGPSViaje>>> GetLogsPorViaje(Guid idViaje, [FromQuery] DateTime? fechaInicio, [FromQuery] DateTime? fechaFin)
        {
            var logs = context.LogGPSViaje.Where(l => l.IdViaje == idViaje);

            if (fechaInicio.HasValue)
            {
                logs = logs.Where(l => l.Timestamp >= fechaInicio.Value.ToUniversalTime());
            }

            if (fechaFin.HasValue)
            {
                logs = logs.Where(l => l.Timestamp <= fechaFin.Value.ToUniversalTime());
            }

            var listaLogs = await logs.OrderBy(l => l.Timestamp).ToListAsync();

            if (!listaLogs.Any())
            {
                return NotFound($"No se encontraron registros de GPS para el viaje con ID '{idViaje}'.");
            }

            return Ok(listaLogs);
        }

        // POST: api/LogGPSViaje
        [HttpPost]
        public async Task<ActionResult<LogGPSViaje>> PostLogGPSViaje([FromBody] LogGPSViaje logGPSViaje)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var viaje = await context.Viaje.FindAsync(logGPSViaje.IdViaje);
            if (viaje == null)
            {
                return BadRequest($"El viaje con ID '{logGPSViaje.IdViaje}' no existe.");
            }

            // Validación de la lógica de negocio: solo se pueden registrar logs para viajes en curso.
            if (viaje.EstadoViaje != "en_curso")
            {
                return BadRequest($"No se pueden registrar logs para un viaje con estado '{viaje.EstadoViaje}'. El estado debe ser 'en_curso'.");
            }

            // Genera un nuevo GUID para la clave primaria del log
            logGPSViaje.Id = Guid.NewGuid();

            context.LogGPSViaje.Add(logGPSViaje);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetLogGPSViaje", new { id = logGPSViaje.Id }, logGPSViaje);
        }

    }
}
