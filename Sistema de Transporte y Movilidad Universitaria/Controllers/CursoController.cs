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
    public class CursoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CursoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Curso
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Curso>>> GetCursos()
        {
            return Ok(await context.Curso.ToListAsync());
        }

        // GET: api/Curso/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Curso>> GetCurso(int id)
        {
            var curso = await context.Curso.FindAsync(id);

            if (curso == null)
            {
                return NotFound("Curso no encontrado.");
            }

            return Ok(curso);
        }

        // POST: api/Curso
        [HttpPost]
        public async Task<ActionResult<Curso>> PostCurso([FromBody] Curso curso)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var carreraExiste = await context.Carrera.AnyAsync(c => c.Id == curso.IdCarrera);
            if (!carreraExiste)
            {
                return BadRequest($"La carrera con ID '{curso.IdCarrera}' no existe.");
            }

            var nombreExiste = await context.Curso.AnyAsync(c =>
                c.Nombre.ToLower() == curso.Nombre.ToLower() && c.IdCarrera == curso.IdCarrera);
            if (nombreExiste)
            {
                return BadRequest("Ya existe un curso con el mismo nombre para esta carrera.");
            }

            var codigoExiste = await context.Curso.AnyAsync(c =>
                c.Codigo.ToLower() == curso.Codigo.ToLower() && c.IdCarrera == curso.IdCarrera);
            if (codigoExiste)
            {
                return BadRequest("Ya existe un curso con el mismo código para esta carrera.");
            }

            context.Curso.Add(curso);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCurso", new { id = curso.Id }, curso);
        }

        // PUT: api/Curso/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCurso(int id, [FromBody] Curso curso)
        {
            if (id != curso.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cursoToUpdate = await context.Curso.FindAsync(id);
            if (cursoToUpdate == null)
            {
                return NotFound("Curso no encontrado.");
            }

            if (cursoToUpdate.IdCarrera != curso.IdCarrera)
            {
                var carreraExiste = await context.Carrera.AnyAsync(c => c.Id == curso.IdCarrera);
                if (!carreraExiste)
                {
                    return BadRequest($"La carrera con ID '{curso.IdCarrera}' no existe.");
                }
            }

            var nombreDuplicado = await context.Curso.AnyAsync(c =>
                c.Nombre.ToLower() == curso.Nombre.ToLower() && c.IdCarrera == curso.IdCarrera && c.Id != id);
            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro curso con el mismo nombre para esta carrera.");
            }

            var codigoDuplicado = await context.Curso.AnyAsync(c =>
                c.Codigo.ToLower() == curso.Codigo.ToLower() && c.IdCarrera == curso.IdCarrera && c.Id != id);
            if (codigoDuplicado)
            {
                return BadRequest("Ya existe otro curso con el mismo código para esta carrera.");
            }

            context.Entry(cursoToUpdate).CurrentValues.SetValues(curso);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Curso.AnyAsync(e => e.Id == id))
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
