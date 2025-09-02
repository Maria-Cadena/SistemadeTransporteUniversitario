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
    public class SeguimientoPasajeroController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public SeguimientoPasajeroController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/SeguimientoPasajero
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SeguimientoPasajero>>> GetSeguimientos()
        {
            return Ok(await context.SeguimientoPasajero.ToListAsync());
        }

        // GET: api/SeguimientoPasajero/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SeguimientoPasajero>> GetSeguimiento(long id)
        {
            var seguimiento = await context.SeguimientoPasajero.FindAsync(id);

            if (seguimiento == null)
            {
                return NotFound("Seguimiento de pasajero no encontrado.");
            }

            return Ok(seguimiento);
        }

        // GET: api/SeguimientoPasajero/pasajero-viaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("pasajero-viaje/{idPasajeroViaje}")]
        public async Task<ActionResult<SeguimientoPasajero>> GetSeguimientoPorPasajero(Guid idPasajeroViaje)
        {
            var seguimiento = await context.SeguimientoPasajero.FirstOrDefaultAsync(s => s.IdPasajeroViaje == idPasajeroViaje);

            if (seguimiento == null)
            {
                return NotFound($"No se encontró seguimiento para el registro de pasajero-viaje con ID '{idPasajeroViaje}'.");
            }

            return Ok(seguimiento);
        }

        // POST: api/SeguimientoPasajero
        // Este endpoint es para registrar el abordaje de un pasajero
        [HttpPost]
        public async Task<ActionResult<SeguimientoPasajero>> PostSeguimiento([FromBody] SeguimientoPasajero seguimiento)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var pasajeroViajeExiste = await context.PasajeroViaje.AnyAsync(pv => pv.Id == seguimiento.IdPasajeroViaje);
            if (!pasajeroViajeExiste)
            {
                return BadRequest($"El registro de pasajero-viaje con ID '{seguimiento.IdPasajeroViaje}' no existe.");
            }

            var seguimientoYaExiste = await context.SeguimientoPasajero.AnyAsync(s => s.IdPasajeroViaje == seguimiento.IdPasajeroViaje);
            if (seguimientoYaExiste)
            {
                return BadRequest("Ya existe un registro de seguimiento para este pasajero-viaje. Use PUT para actualizar el descenso.");
            }

            seguimiento.FechaAbordaje = DateTime.UtcNow;

            context.SeguimientoPasajero.Add(seguimiento);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetSeguimiento", new { id = seguimiento.Id }, seguimiento);
        }

        // PUT: api/SeguimientoPasajero/5
        // Este endpoint se usa principalmente para registrar la fecha de descenso
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSeguimiento(long id, [FromBody] SeguimientoPasajero seguimiento)
        {
            if (id != seguimiento.Id)
            {
                return BadRequest("El ID del seguimiento no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var seguimientoToUpdate = await context.SeguimientoPasajero.FindAsync(id);
            if (seguimientoToUpdate == null)
            {
                return NotFound("Seguimiento de pasajero no encontrado.");
            }

            if (seguimiento.FechaDescenso.HasValue && seguimiento.FechaDescenso.Value < seguimientoToUpdate.FechaAbordaje)
            {
                return BadRequest("La fecha de descenso no puede ser anterior a la fecha de abordaje.");
            }

            // Solo se actualizan los campos de fecha que pueden cambiar
            seguimientoToUpdate.FechaAbordaje = seguimiento.FechaAbordaje;
            seguimientoToUpdate.FechaDescenso = seguimiento.FechaDescenso;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.SeguimientoPasajero.AnyAsync(e => e.Id == id))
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
