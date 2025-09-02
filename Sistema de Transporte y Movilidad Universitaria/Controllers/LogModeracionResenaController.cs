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
    public class LogModeracionResenaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public LogModeracionResenaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LogModeracionResena>>> GetLogs()
        {
            return Ok(await context.LogModeracionResena.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LogModeracionResena>> GetLog(long id)
        {
            var log = await context.LogModeracionResena.FindAsync(id);

            if (log == null)
            {
                return NotFound("No se encontro el registro de moderacion.");
            }

            return Ok(log);
        }

        [HttpGet("resena/{idResena}")]
        public async Task<ActionResult<IEnumerable<LogModeracionResena>>> GetLogsPorResena(long idResena)
        {
            var logs = await context.LogModeracionResena
                                     .Where(l => l.IdResena == idResena)
                                     .OrderByDescending(l => l.FechaAccion)
                                     .ToListAsync();

            if (!logs.Any())
            {
                return NotFound($"No se encontraron registros de moderacion para la reseña con ID '{idResena}'.");
            }

            return Ok(logs);
        }

        [HttpGet("moderador/{idUsuarioModerador}")]
        public async Task<ActionResult<IEnumerable<LogModeracionResena>>> GetLogsPorModerador(Guid idUsuarioModerador)
        {
            var logs = await context.LogModeracionResena
                                     .Where(l => l.IdUsuarioModerador == idUsuarioModerador)
                                     .OrderByDescending(l => l.FechaAccion)
                                     .ToListAsync();

            if (!logs.Any())
            {
                return NotFound($"No se encontraron registros de moderacion para el usuario con ID '{idUsuarioModerador}'.");
            }

            return Ok(logs);
        }

        [HttpPost]
        public async Task<ActionResult<LogModeracionResena>> PostLogModeracionResena([FromBody] LogModeracionResena logModeracionResena)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resenaExiste = await context.Resena.AnyAsync(r => r.Id == logModeracionResena.IdResena);
            if (!resenaExiste)
            {
                return BadRequest($"La reseña con ID '{logModeracionResena.IdResena}' no existe.");
            }

            var moderadorExiste = await context.Usuario.AnyAsync(u => u.Id == logModeracionResena.IdUsuarioModerador && u.EsActivo);
            if (!moderadorExiste)
            {
                return BadRequest($"El usuario moderador con ID '{logModeracionResena.IdUsuarioModerador}' no existe o no esta activo.");
            }

            context.LogModeracionResena.Add(logModeracionResena);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetLog", new { id = logModeracionResena.Id }, logModeracionResena);
        }
    }
}
