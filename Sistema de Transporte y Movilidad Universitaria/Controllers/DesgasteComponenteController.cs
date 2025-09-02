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
    public class DesgasteComponenteController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public DesgasteComponenteController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/DesgasteComponente
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DesgasteComponente>>> GetDesgasteComponentes()
        {
            return Ok(await context.DesgasteComponente.ToListAsync());
        }

        // GET: api/DesgasteComponente/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DesgasteComponente>> GetDesgasteComponente(long id)
        {
            var desgaste = await context.DesgasteComponente.FindAsync(id);

            if (desgaste == null)
            {
                return NotFound("Registro de desgaste no encontrado.");
            }

            return Ok(desgaste);
        }

        // GET: api/DesgasteComponente/historial/1/Frenos
        [HttpGet("historial/{idVehiculo}/{nombreComponente}")]
        public async Task<ActionResult<IEnumerable<DesgasteComponente>>> GetHistorialPorVehiculoYComponente(int idVehiculo, string nombreComponente)
        {
            var historial = await context.DesgasteComponente
                                          .Where(d => d.IdVehiculo == idVehiculo && d.Nombre.ToLower() == nombreComponente.ToLower())
                                          .ToListAsync();

            if (!historial.Any())
            {
                return NotFound($"No se encontraron registros de desgaste para el componente '{nombreComponente}' en el vehículo con ID '{idVehiculo}'.");
            }

            return Ok(historial);
        }

        // POST: api/DesgasteComponente
        [HttpPost]
        public async Task<ActionResult<DesgasteComponente>> PostDesgasteComponente([FromBody] DesgasteComponente desgasteComponente)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var vehiculoExiste = await context.Vehiculo.AnyAsync(v => v.Id == desgasteComponente.IdVehiculo);
            if (!vehiculoExiste)
            {
                return BadRequest($"El vehículo con ID '{desgasteComponente.IdVehiculo}' no existe.");
            }

            context.DesgasteComponente.Add(desgasteComponente);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetDesgasteComponente", new { id = desgasteComponente.Id }, desgasteComponente);
        }

        // PUT: api/DesgasteComponente/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDesgasteComponente(long id, [FromBody] DesgasteComponente desgasteComponente)
        {
            if (id != desgasteComponente.Id)
            {
                return BadRequest("El ID del registro de desgaste no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var desgasteToUpdate = await context.DesgasteComponente.FindAsync(id);
            if (desgasteToUpdate == null)
            {
                return NotFound("Registro de desgaste no encontrado.");
            }

            if (desgasteToUpdate.IdVehiculo != desgasteComponente.IdVehiculo)
            {
                var vehiculoExiste = await context.Vehiculo.AnyAsync(v => v.Id == desgasteComponente.IdVehiculo);
                if (!vehiculoExiste)
                {
                    return BadRequest($"El vehículo con ID '{desgasteComponente.IdVehiculo}' no existe.");
                }
            }

            context.Entry(desgasteToUpdate).CurrentValues.SetValues(desgasteComponente);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.DesgasteComponente.AnyAsync(e => e.Id == id))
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
