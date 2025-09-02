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
    public class RegistroAsistenciaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RegistroAsistenciaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<ActionResult<IEnumerable<RegistroAsistencia>>> GetAsistenciaPorUsuario(Guid idUsuario)
        {
            var registros = await context.RegistroAsistencia
                .Where(ra => ra.IdUsuario == idUsuario)
                .OrderByDescending(ra => ra.Fecha)
                .ThenByDescending(ra => ra.HoraEntrada)
                .ToListAsync();

            if (!registros.Any())
            {
                return NotFound($"No se encontraron registros de asistencia para el usuario con ID '{idUsuario}'.");
            }

            return Ok(registros);
        }

        [HttpGet("fecha")]
        public async Task<ActionResult<IEnumerable<RegistroAsistencia>>> GetAsistenciaPorFecha([FromQuery] DateTime fecha)
        {
            var registros = await context.RegistroAsistencia
                .Where(ra => ra.Fecha.Date == fecha.Date)
                .OrderBy(ra => ra.HoraEntrada)
                .ToListAsync();

            if (!registros.Any())
            {
                return NotFound($"No se encontraron registros de asistencia para la fecha '{fecha.ToShortDateString()}'.");
            }

            return Ok(registros);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RegistroAsistencia>> GetRegistroAsistencia(long id)
        {
            var registro = await context.RegistroAsistencia.FindAsync(id);

            if (registro == null)
            {
                return NotFound("Registro de asistencia no encontrado.");
            }

            return Ok(registro);
        }

        [HttpPost("entrada")]
        public async Task<ActionResult<RegistroAsistencia>> RegistrarEntrada([FromBody] RegistroAsistencia registroAsistencia)
        {
            var hoy = DateTime.Today;

            var registroExistente = await context.RegistroAsistencia
                .FirstOrDefaultAsync(ra => ra.IdUsuario == registroAsistencia.IdUsuario && ra.Fecha.Date == hoy.Date);

            if (registroExistente != null)
            {
                return Conflict("Ya existe un registro de asistencia para este usuario en el día de hoy. Por favor, actualice el registro existente para la hora de salida.");
            }

            if (!await context.Usuario.AnyAsync(u => u.Id == registroAsistencia.IdUsuario && u.EsActivo))
            {
                return BadRequest($"El usuario con ID '{registroAsistencia.IdUsuario}' no existe o no esta activo.");
            }

            registroAsistencia.Fecha = hoy;
            registroAsistencia.HoraEntrada = DateTime.Now.TimeOfDay;
            registroAsistencia.HoraSalida = null;

            context.RegistroAsistencia.Add(registroAsistencia);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRegistroAsistencia", new { id = registroAsistencia.Id }, registroAsistencia);
        }

        [HttpPut("salida/{idUsuario}")]
        public async Task<IActionResult> RegistrarSalida(Guid idUsuario)
        {
            var hoy = DateTime.Today;

            var registro = await context.RegistroAsistencia
                .FirstOrDefaultAsync(ra => ra.IdUsuario == idUsuario && ra.Fecha.Date == hoy.Date);

            if (registro == null)
            {
                return NotFound("No se encontró un registro de entrada para este usuario en el día de hoy.");
            }

            if (registro.HoraSalida.HasValue)
            {
                return BadRequest("La hora de salida para este registro ya ha sido establecida.");
            }

            registro.HoraSalida = DateTime.Now.TimeOfDay;
            context.Entry(registro).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RegistroAsistenciaExists(registro.Id))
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

        private bool RegistroAsistenciaExists(long id)
        {
            return context.RegistroAsistencia.Any(e => e.Id == id);
        }
    }
}
