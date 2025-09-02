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
    public class LogInspeccionController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext _context;

        public LogInspeccionController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            _context = context;
        }

        // GET: api/LogInspeccion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LogInspeccion>>> GetLogsInspeccion()
        {
            return Ok(await _context.LogInspeccion.ToListAsync());
        }

        // GET: api/LogInspeccion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LogInspeccion>> GetLogInspeccion(long id)
        {
            var logInspeccion = await _context.LogInspeccion.FindAsync(id);

            if (logInspeccion == null)
            {
                return NotFound("Log de inspección no encontrado.");
            }

            return Ok(logInspeccion);
        }

        // POST: api/LogInspeccion
        [HttpPost]
        public async Task<ActionResult<LogInspeccion>> PostLogInspeccion([FromBody] LogInspeccion logInspeccion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var vehiculoExiste = await _context.Vehiculo.AnyAsync(v => v.Id == logInspeccion.IdVehiculo);
            if (!vehiculoExiste)
            {
                return BadRequest($"El vehículo con ID '{logInspeccion.IdVehiculo}' no existe.");
            }

            if (logInspeccion.IdTipoInspeccion.HasValue)
            {
                var tipoInspeccionExiste = await _context.TipoInspeccion.AnyAsync(ti => ti.Id == logInspeccion.IdTipoInspeccion.Value);
                if (!tipoInspeccionExiste)
                {
                    return BadRequest($"El tipo de inspección con ID '{logInspeccion.IdTipoInspeccion.Value}' no existe.");
                }
            }

            _context.LogInspeccion.Add(logInspeccion);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLogInspeccion", new { id = logInspeccion.Id }, logInspeccion);
        }

        // PUT: api/LogInspeccion/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLogInspeccion(long id, [FromBody] LogInspeccion logInspeccion)
        {
            if (id != logInspeccion.Id)
            {
                return BadRequest("El ID del log de inspección no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var logToUpdate = await _context.LogInspeccion.FindAsync(id);
            if (logToUpdate == null)
            {
                return NotFound("Log de inspección no encontrado.");
            }

            if (logToUpdate.IdVehiculo != logInspeccion.IdVehiculo)
            {
                var vehiculoExiste = await _context.Vehiculo.AnyAsync(v => v.Id == logInspeccion.IdVehiculo);
                if (!vehiculoExiste)
                {
                    return BadRequest($"El vehículo con ID '{logInspeccion.IdVehiculo}' no existe.");
                }
            }

            if (logInspeccion.IdTipoInspeccion.HasValue && logToUpdate.IdTipoInspeccion != logInspeccion.IdTipoInspeccion.Value)
            {
                var tipoInspeccionExiste = await _context.TipoInspeccion.AnyAsync(ti => ti.Id == logInspeccion.IdTipoInspeccion.Value);
                if (!tipoInspeccionExiste)
                {
                    return BadRequest($"El tipo de inspección con ID '{logInspeccion.IdTipoInspeccion.Value}' no existe.");
                }
            }

            _context.Entry(logToUpdate).CurrentValues.SetValues(logInspeccion);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.LogInspeccion.AnyAsync(e => e.Id == id))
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
