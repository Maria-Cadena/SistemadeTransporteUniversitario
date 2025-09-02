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
    public class AsignacionDocenteCursoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public AsignacionDocenteCursoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/AsignacionDocenteCurso
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AsignacionDocenteCurso>>> GetAsignacionesDocenteCurso()
        {
            return Ok(await context.AsignacionDocenteCurso.ToListAsync());
        }

        // GET: api/AsignacionDocenteCurso/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AsignacionDocenteCurso>> GetAsignacionDocenteCurso(long id)
        {
            var asignacion = await context.AsignacionDocenteCurso.FindAsync(id);

            if (asignacion == null)
            {
                return NotFound("Asignación de docente a curso no encontrada.");
            }

            return Ok(asignacion);
        }

        // POST: api/AsignacionDocenteCurso
        [HttpPost]
        public async Task<ActionResult<AsignacionDocenteCurso>> PostAsignacionDocenteCurso([FromBody] AsignacionDocenteCurso asignacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cursoExiste = await context.Curso.AnyAsync(c => c.Id == asignacion.IdCurso);
            if (!cursoExiste)
            {
                return BadRequest($"El curso con ID '{asignacion.IdCurso}' no existe.");
            }

            var docenteExiste = await context.Docente.AnyAsync(d => d.Id == asignacion.IdDocente);
            if (!docenteExiste)
            {
                return BadRequest($"El docente con ID '{asignacion.IdDocente}' no existe.");
            }

            var asignacionExiste = await context.AsignacionDocenteCurso.AnyAsync(adc =>
                adc.IdCurso == asignacion.IdCurso && adc.IdDocente == asignacion.IdDocente);
            if (asignacionExiste)
            {
                return BadRequest("Esta asignación de docente a curso ya existe.");
            }

            context.AsignacionDocenteCurso.Add(asignacion);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetAsignacionDocenteCurso", new { id = asignacion.Id }, asignacion);
        }

        // PUT: api/AsignacionDocenteCurso/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsignacionDocenteCurso(long id, [FromBody] AsignacionDocenteCurso asignacion)
        {
            if (id != asignacion.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var asignacionToUpdate = await context.AsignacionDocenteCurso.FindAsync(id);
            if (asignacionToUpdate == null)
            {
                return NotFound("Asignación de docente a curso no encontrada.");
            }

            if (asignacionToUpdate.IdCurso != asignacion.IdCurso)
            {
                var cursoExiste = await context.Curso.AnyAsync(c => c.Id == asignacion.IdCurso);
                if (!cursoExiste)
                {
                    return BadRequest($"El curso con ID '{asignacion.IdCurso}' no existe.");
                }
            }

            if (asignacionToUpdate.IdDocente != asignacion.IdDocente)
            {
                var docenteExiste = await context.Docente.AnyAsync(d => d.Id == asignacion.IdDocente);
                if (!docenteExiste)
                {
                    return BadRequest($"El docente con ID '{asignacion.IdDocente}' no existe.");
                }
            }

            var asignacionDuplicada = await context.AsignacionDocenteCurso.AnyAsync(adc =>
                adc.IdCurso == asignacion.IdCurso &&
                adc.IdDocente == asignacion.IdDocente &&
                adc.Id != id);

            if (asignacionDuplicada)
            {
                return BadRequest("Esta asignación de docente a curso ya existe.");
            }

            context.Entry(asignacionToUpdate).CurrentValues.SetValues(asignacion);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.AsignacionDocenteCurso.AnyAsync(e => e.Id == id))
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
