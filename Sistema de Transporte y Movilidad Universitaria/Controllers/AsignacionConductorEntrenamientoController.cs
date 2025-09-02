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
    public class AsignacionConductorEntrenamientoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public AsignacionConductorEntrenamientoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/AsignacionConductorEntrenamiento
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AsignacionConductorEntrenamiento>>> GetAsignacionesConductorEntrenamiento()
        {
            return Ok(await context.AsignacionConductorEntrenamiento.ToListAsync());
        }

        // GET: api/AsignacionConductorEntrenamiento/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AsignacionConductorEntrenamiento>> GetAsignacionConductorEntrenamiento(long id)
        {
            var asignacion = await context.AsignacionConductorEntrenamiento.FindAsync(id);

            if (asignacion == null)
            {
                return NotFound("Asignación de conductor a entrenamiento no encontrada.");
            }

            return Ok(asignacion);
        }

        // GET: api/AsignacionConductorEntrenamiento/conductor/1
        [HttpGet("conductor/{idConductor}")]
        public async Task<ActionResult<IEnumerable<AsignacionConductorEntrenamiento>>> GetEntrenamientosPorConductor(long idConductor)
        {
            var entrenamientos = await context.AsignacionConductorEntrenamiento
                                               .Where(ace => ace.IdConductor == idConductor)
                                               .ToListAsync();

            if (!entrenamientos.Any())
            {
                return NotFound($"No se encontraron entrenamientos para el conductor con ID '{idConductor}'.");
            }

            return Ok(entrenamientos);
        }

        // POST: api/AsignacionConductorEntrenamiento
        [HttpPost]
        public async Task<ActionResult<AsignacionConductorEntrenamiento>> PostAsignacionConductorEntrenamiento([FromBody] AsignacionConductorEntrenamiento asignacionConductorEntrenamiento)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var conductorExiste = await context.Conductor.AnyAsync(c => c.Id == asignacionConductorEntrenamiento.IdConductor);
            if (!conductorExiste)
            {
                return BadRequest($"El conductor con ID '{asignacionConductorEntrenamiento.IdConductor}' no existe.");
            }

            var entrenamientoExiste = await context.EntrenamientoConductor.AnyAsync(e => e.Id == asignacionConductorEntrenamiento.IdEntrenamiento);
            if (!entrenamientoExiste)
            {
                return BadRequest($"El entrenamiento con ID '{asignacionConductorEntrenamiento.IdEntrenamiento}' no existe.");
            }

            var asignacionExiste = await context.AsignacionConductorEntrenamiento.AnyAsync(ace =>
                ace.IdConductor == asignacionConductorEntrenamiento.IdConductor &&
                ace.IdEntrenamiento == asignacionConductorEntrenamiento.IdEntrenamiento);

            if (asignacionExiste)
            {
                return BadRequest("Este conductor ya está asignado a este entrenamiento.");
            }

            context.AsignacionConductorEntrenamiento.Add(asignacionConductorEntrenamiento);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetAsignacionConductorEntrenamiento", new { id = asignacionConductorEntrenamiento.Id }, asignacionConductorEntrenamiento);
        }

        // PUT: api/AsignacionConductorEntrenamiento/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsignacionConductorEntrenamiento(long id, [FromBody] AsignacionConductorEntrenamiento asignacionConductorEntrenamiento)
        {
            if (id != asignacionConductorEntrenamiento.Id)
            {
                return BadRequest("El ID de la asignación no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var asignacionToUpdate = await context.AsignacionConductorEntrenamiento.FindAsync(id);
            if (asignacionToUpdate == null)
            {
                return NotFound("Asignación de conductor a entrenamiento no encontrada.");
            }

            if (asignacionToUpdate.IdConductor != asignacionConductorEntrenamiento.IdConductor)
            {
                var conductorExiste = await context.Conductor.AnyAsync(c => c.Id == asignacionConductorEntrenamiento.IdConductor);
                if (!conductorExiste)
                {
                    return BadRequest($"El conductor con ID '{asignacionConductorEntrenamiento.IdConductor}' no existe.");
                }
            }

            if (asignacionToUpdate.IdEntrenamiento != asignacionConductorEntrenamiento.IdEntrenamiento)
            {
                var entrenamientoExiste = await context.EntrenamientoConductor.AnyAsync(e => e.Id == asignacionConductorEntrenamiento.IdEntrenamiento);
                if (!entrenamientoExiste)
                {
                    return BadRequest($"El entrenamiento con ID '{asignacionConductorEntrenamiento.IdEntrenamiento}' no existe.");
                }
            }

            var asignacionDuplicada = await context.AsignacionConductorEntrenamiento.AnyAsync(ace =>
                ace.IdConductor == asignacionConductorEntrenamiento.IdConductor &&
                ace.IdEntrenamiento == asignacionConductorEntrenamiento.IdEntrenamiento &&
                ace.Id != id);

            if (asignacionDuplicada)
            {
                return BadRequest("Ya existe otra asignación de este conductor a este entrenamiento.");
            }

            context.Entry(asignacionToUpdate).CurrentValues.SetValues(asignacionConductorEntrenamiento);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.AsignacionConductorEntrenamiento.AnyAsync(e => e.Id == id))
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
