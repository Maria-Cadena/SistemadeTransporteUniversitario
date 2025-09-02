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
    public class RegistroAccidenteController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RegistroAccidenteController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/RegistroAccidente
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RegistroAccidente>>> GetRegistrosAccidentes()
        {
            return Ok(await context.RegistroAccidente.ToListAsync());
        }

        // GET: api/RegistroAccidente/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RegistroAccidente>> GetRegistroAccidente(long id)
        {
            var registro = await context.RegistroAccidente.FindAsync(id);

            if (registro == null)
            {
                return NotFound("Registro de accidente no encontrado.");
            }

            return Ok(registro);
        }

        // GET: api/RegistroAccidente/vehiculo/1
        [HttpGet("vehiculo/{idVehiculo}")]
        public async Task<ActionResult<IEnumerable<RegistroAccidente>>> GetHistorialPorVehiculo(int idVehiculo)
        {
            var historial = await context.RegistroAccidente
                                          .Where(ra => ra.IdVehiculo == idVehiculo)
                                          .ToListAsync();

            if (!historial.Any())
            {
                return NotFound($"No se encontraron registros de accidentes para el vehículo con ID '{idVehiculo}'.");
            }

            return Ok(historial);
        }

        // GET: api/RegistroAccidente/conductor/1
        [HttpGet("conductor/{idConductor}")]
        public async Task<ActionResult<IEnumerable<RegistroAccidente>>> GetHistorialPorConductor(long idConductor)
        {
            var historial = await context.RegistroAccidente
                                          .Where(ra => ra.IdConductor == idConductor)
                                          .ToListAsync();

            if (!historial.Any())
            {
                return NotFound($"No se encontraron registros de accidentes para el conductor con ID '{idConductor}'.");
            }

            return Ok(historial);
        }

        // POST: api/RegistroAccidente
        [HttpPost]
        public async Task<ActionResult<RegistroAccidente>> PostRegistroAccidente([FromBody] RegistroAccidente registroAccidente)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var vehiculoExiste = await context.Vehiculo.AnyAsync(v => v.Id == registroAccidente.IdVehiculo);
            if (!vehiculoExiste)
            {
                return BadRequest($"El vehículo con ID '{registroAccidente.IdVehiculo}' no existe.");
            }

            if (registroAccidente.IdConductor.HasValue)
            {
                var conductorExiste = await context.Conductor.AnyAsync(c => c.Id == registroAccidente.IdConductor.Value);
                if (!conductorExiste)
                {
                    return BadRequest($"El conductor con ID '{registroAccidente.IdConductor.Value}' no existe.");
                }
            }

            context.RegistroAccidente.Add(registroAccidente);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRegistroAccidente", new { id = registroAccidente.Id }, registroAccidente);
        }


    }
}
