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
    public class AsignacionEstudianteCarreraController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public AsignacionEstudianteCarreraController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/AsignacionEstudianteCarrera
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AsignacionEstudianteCarrera>>> GetAsignacionesEstudianteCarrera()
        {
            return Ok(await context.AsignacionEstudianteCarrera.ToListAsync());
        }

        // GET: api/AsignacionEstudianteCarrera/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AsignacionEstudianteCarrera>> GetAsignacionEstudianteCarrera(long id)
        {
            var asignacion = await context.AsignacionEstudianteCarrera.FindAsync(id);

            if (asignacion == null)
            {
                return NotFound("Asignación de estudiante a carrera no encontrada.");
            }

            return Ok(asignacion);
        }

        // POST: api/AsignacionEstudianteCarrera
        [HttpPost]
        public async Task<ActionResult<AsignacionEstudianteCarrera>> PostAsignacionEstudianteCarrera([FromBody] AsignacionEstudianteCarrera asignacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var carreraExiste = await context.Carrera.AnyAsync(c => c.Id == asignacion.IdCarrera);
            if (!carreraExiste)
            {
                return BadRequest($"La carrera con ID '{asignacion.IdCarrera}' no existe.");
            }

            var estudianteExiste = await context.Estudiante.AnyAsync(e => e.Id == asignacion.IdEstudiante);
            if (!estudianteExiste)
            {
                return BadRequest($"El estudiante con ID '{asignacion.IdEstudiante}' no existe.");
            }

            var asignacionExiste = await context.AsignacionEstudianteCarrera.AnyAsync(aec =>
                aec.IdCarrera == asignacion.IdCarrera && aec.IdEstudiante == asignacion.IdEstudiante);
            if (asignacionExiste)
            {
                return BadRequest("Esta asignación de estudiante a carrera ya existe.");
            }

            context.AsignacionEstudianteCarrera.Add(asignacion);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetAsignacionEstudianteCarrera", new { id = asignacion.Id }, asignacion);
        }

        // PUT: api/AsignacionEstudianteCarrera/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsignacionEstudianteCarrera(long id, [FromBody] AsignacionEstudianteCarrera asignacion)
        {
            if (id != asignacion.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var asignacionToUpdate = await context.AsignacionEstudianteCarrera.FindAsync(id);
            if (asignacionToUpdate == null)
            {
                return NotFound("Asignación de estudiante a carrera no encontrada.");
            }

            if (asignacionToUpdate.IdCarrera != asignacion.IdCarrera)
            {
                var carreraExiste = await context.Carrera.AnyAsync(c => c.Id == asignacion.IdCarrera);
                if (!carreraExiste)
                {
                    return BadRequest($"La carrera con ID '{asignacion.IdCarrera}' no existe.");
                }
            }

            if (asignacionToUpdate.IdEstudiante != asignacion.IdEstudiante)
            {
                var estudianteExiste = await context.Estudiante.AnyAsync(e => e.Id == asignacion.IdEstudiante);
                if (!estudianteExiste)
                {
                    return BadRequest($"El estudiante con ID '{asignacion.IdEstudiante}' no existe.");
                }
            }

            var asignacionDuplicada = await context.AsignacionEstudianteCarrera.AnyAsync(aec =>
                aec.IdCarrera == asignacion.IdCarrera &&
                aec.IdEstudiante == asignacion.IdEstudiante &&
                aec.Id != id);

            if (asignacionDuplicada)
            {
                return BadRequest("Esta asignación de estudiante a carrera ya existe.");
            }

            context.Entry(asignacionToUpdate).CurrentValues.SetValues(asignacion);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.AsignacionEstudianteCarrera.AnyAsync(e => e.Id == id))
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

        // DELETE: api/AsignacionEstudianteCarrera/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsignacionEstudianteCarrera(long id)
        {
            var asignacion = await context.AsignacionEstudianteCarrera.FindAsync(id);
            if (asignacion == null)
            {
                return NotFound("Asignación de estudiante a carrera no encontrada.");
            }

            context.AsignacionEstudianteCarrera.Remove(asignacion);
            await context.SaveChangesAsync();

            return NoContent();
        }
    }
}
