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
    public class HistorialMantenimientoPreventivoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public HistorialMantenimientoPreventivoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/HistorialMantenimientoPreventivo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HistorialMantenimientoPreventivo>>> GetHistorialesMantenimientoPreventivo()
        {
            return Ok(await context.HistorialMantenimientoPreventivo.ToListAsync());
        }

        // GET: api/HistorialMantenimientoPreventivo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<HistorialMantenimientoPreventivo>> GetHistorialMantenimientoPreventivo(long id)
        {
            var historial = await context.HistorialMantenimientoPreventivo.FindAsync(id);

            if (historial == null)
            {
                return NotFound("Historial de mantenimiento preventivo no encontrado.");
            }

            return Ok(historial);
        }

        // GET: api/HistorialMantenimientoPreventivo/vehiculo/1
        [HttpGet("vehiculo/{idVehiculo}")]
        public async Task<ActionResult<IEnumerable<HistorialMantenimientoPreventivo>>> GetHistorialesPorVehiculo(int idVehiculo)
        {
            var historiales = await context.HistorialMantenimientoPreventivo
                                          .Where(h => h.IdVehiculo == idVehiculo)
                                          .ToListAsync();

            if (!historiales.Any())
            {
                return NotFound($"No se encontraron mantenimientos preventivos para el vehículo con ID '{idVehiculo}'.");
            }

            return Ok(historiales);
        }

        // POST: api/HistorialMantenimientoPreventivo
        [HttpPost]
        public async Task<ActionResult<HistorialMantenimientoPreventivo>> PostHistorialMantenimientoPreventivo([FromBody] HistorialMantenimientoPreventivo historial)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var vehiculoExiste = await context.Vehiculo.AnyAsync(v => v.Id == historial.IdVehiculo);
            if (!vehiculoExiste)
            {
                return BadRequest($"El vehículo con ID '{historial.IdVehiculo}' no existe.");
            }

            if (historial.FechaRealizada.HasValue && historial.FechaRealizada.Value.Date < historial.FechaProgramada.Date)
            {
                return BadRequest("La fecha de realización no puede ser anterior a la fecha programada.");
            }

            context.HistorialMantenimientoPreventivo.Add(historial);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetHistorialMantenimientoPreventivo", new { id = historial.Id }, historial);
        }

        // PUT: api/HistorialMantenimientoPreventivo/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHistorialMantenimientoPreventivo(long id, [FromBody] HistorialMantenimientoPreventivo historial)
        {
            if (id != historial.Id)
            {
                return BadRequest("El ID del historial no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var historialToUpdate = await context.HistorialMantenimientoPreventivo.FindAsync(id);
            if (historialToUpdate == null)
            {
                return NotFound("Historial de mantenimiento preventivo no encontrado.");
            }

            if (historialToUpdate.IdVehiculo != historial.IdVehiculo)
            {
                var vehiculoExiste = await context.Vehiculo.AnyAsync(v => v.Id == historial.IdVehiculo);
                if (!vehiculoExiste)
                {
                    return BadRequest($"El vehículo con ID '{historial.IdVehiculo}' no existe.");
                }
            }

            if (historial.FechaRealizada.HasValue && historial.FechaRealizada.Value.Date < historial.FechaProgramada.Date)
            {
                return BadRequest("La fecha de realización no puede ser anterior a la fecha programada.");
            }

            context.Entry(historialToUpdate).CurrentValues.SetValues(historial);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.HistorialMantenimientoPreventivo.AnyAsync(e => e.Id == id))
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
