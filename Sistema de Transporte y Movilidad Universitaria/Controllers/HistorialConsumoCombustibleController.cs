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
    public class HistorialConsumoCombustibleController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public HistorialConsumoCombustibleController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/HistorialConsumoCombustible
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HistorialConsumoCombustible>>> GetHistorialConsumoCombustible()
        {
            return Ok(await context.HistorialConsumoCombustible.ToListAsync());
        }

        // GET: api/HistorialConsumoCombustible/5
        [HttpGet("{id}")]
        public async Task<ActionResult<HistorialConsumoCombustible>> GetHistorialConsumoCombustible(long id)
        {
            var historial = await context.HistorialConsumoCombustible.FindAsync(id);

            if (historial == null)
            {
                return NotFound("Historial de consumo no encontrado.");
            }

            return Ok(historial);
        }

        // POST: api/HistorialConsumoCombustible
        [HttpPost]
        public async Task<ActionResult<HistorialConsumoCombustible>> PostHistorialConsumoCombustible([FromBody] HistorialConsumoCombustible historial)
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

            if (historial.IdTipoCombustible.HasValue)
            {
                var tipoCombustibleExiste = await context.TipoCombustible.AnyAsync(tc => tc.Id == historial.IdTipoCombustible.Value);
                if (!tipoCombustibleExiste)
                {
                    return BadRequest($"El tipo de combustible con ID '{historial.IdTipoCombustible.Value}' no existe.");
                }
            }

            context.HistorialConsumoCombustible.Add(historial);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetHistorialConsumoCombustible", new { id = historial.Id }, historial);
        }

        // PUT: api/HistorialConsumoCombustible/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHistorialConsumoCombustible(long id, [FromBody] HistorialConsumoCombustible historial)
        {
            if (id != historial.Id)
            {
                return BadRequest("El ID del historial no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var historialToUpdate = await context.HistorialConsumoCombustible.FindAsync(id);
            if (historialToUpdate == null)
            {
                return NotFound("Historial de consumo no encontrado.");
            }

            if (historialToUpdate.IdVehiculo != historial.IdVehiculo)
            {
                var vehiculoExiste = await context.Vehiculo.AnyAsync(v => v.Id == historial.IdVehiculo);
                if (!vehiculoExiste)
                {
                    return BadRequest($"El vehículo con ID '{historial.IdVehiculo}' no existe.");
                }
            }

            if (historial.IdTipoCombustible.HasValue && historialToUpdate.IdTipoCombustible != historial.IdTipoCombustible.Value)
            {
                var tipoCombustibleExiste = await context.TipoCombustible.AnyAsync(tc => tc.Id == historial.IdTipoCombustible.Value);
                if (!tipoCombustibleExiste)
                {
                    return BadRequest($"El tipo de combustible con ID '{historial.IdTipoCombustible.Value}' no existe.");
                }
            }

            context.Entry(historialToUpdate).CurrentValues.SetValues(historial);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.HistorialConsumoCombustible.AnyAsync(e => e.Id == id))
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
