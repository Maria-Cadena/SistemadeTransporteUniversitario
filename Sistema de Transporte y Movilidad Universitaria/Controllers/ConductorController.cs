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
    public class ConductorController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ConductorController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Conductor
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Conductor>>> GetConductores()
        {
            return Ok(await context.Conductor.ToListAsync());
        }

        // GET: api/Conductor/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Conductor>> GetConductor(long id)
        {
            var conductor = await context.Conductor.FindAsync(id);

            if (conductor == null)
            {
                return NotFound("Conductor no encontrado.");
            }

            return Ok(conductor);
        }

        // POST: api/Conductor
        [HttpPost]
        public async Task<ActionResult<Conductor>> PostConductor([FromBody] Conductor conductor)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == conductor.IdUsuario);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{conductor.IdUsuario}' no existe.");
            }

            if (conductor.IdEmpresa.HasValue)
            {
                var empresaExiste = await context.EmpresaTransporte.AnyAsync(e => e.Id == conductor.IdEmpresa.Value);
                if (!empresaExiste)
                {
                    return BadRequest($"La empresa de transporte con ID '{conductor.IdEmpresa.Value}' no existe.");
                }
            }

            var licenciaExiste = await context.Conductor.AnyAsync(c => c.Licencia.ToLower() == conductor.Licencia.ToLower());
            if (licenciaExiste)
            {
                return BadRequest("Ya existe un conductor con esta licencia.");
            }

            context.Conductor.Add(conductor);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetConductor", new { id = conductor.Id }, conductor);
        }

        // PUT: api/Conductor/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutConductor(long id, [FromBody] Conductor conductor)
        {
            if (id != conductor.Id)
            {
                return BadRequest("El ID del conductor no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var conductorToUpdate = await context.Conductor.FindAsync(id);
            if (conductorToUpdate == null)
            {
                return NotFound("Conductor no encontrado.");
            }

            if (conductorToUpdate.IdUsuario != conductor.IdUsuario)
            {
                var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == conductor.IdUsuario);
                if (!usuarioExiste)
                {
                    return BadRequest($"El usuario con ID '{conductor.IdUsuario}' no existe.");
                }
            }

            if (conductor.IdEmpresa.HasValue && conductorToUpdate.IdEmpresa != conductor.IdEmpresa)
            {
                var empresaExiste = await context.EmpresaTransporte.AnyAsync(e => e.Id == conductor.IdEmpresa.Value);
                if (!empresaExiste)
                {
                    return BadRequest($"La empresa de transporte con ID '{conductor.IdEmpresa.Value}' no existe.");
                }
            }

            var licenciaDuplicada = await context.Conductor.AnyAsync(c =>
                c.Licencia.ToLower() == conductor.Licencia.ToLower() &&
                c.Id != id);

            if (licenciaDuplicada)
            {
                return BadRequest("Ya existe otro conductor con esta licencia.");
            }

            context.Entry(conductorToUpdate).CurrentValues.SetValues(conductor);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Conductor.AnyAsync(e => e.Id == id))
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
