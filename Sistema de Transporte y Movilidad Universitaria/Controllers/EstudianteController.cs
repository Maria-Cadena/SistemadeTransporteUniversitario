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
    public class EstudianteController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public EstudianteController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Estudiante
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Estudiante>>> GetEstudiantes()
        {
            return Ok(await context.Estudiante.ToListAsync());
        }

        // GET: api/Estudiante/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Estudiante>> GetEstudiante(long id)
        {
            var estudiante = await context.Estudiante.FindAsync(id);

            if (estudiante == null)
            {
                return NotFound("Estudiante no encontrado.");
            }

            return Ok(estudiante);
        }
        // GET: api/Estudiante/count
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetEstudianteCount()
        {
            var count = await context.Estudiante.CountAsync();
            return Ok(count);
        }
        // POST: api/Estudiante
        [HttpPost]
        public async Task<ActionResult<Estudiante>> PostEstudiante([FromBody] Estudiante estudiante)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == estudiante.IdUsuario);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{estudiante.IdUsuario}' no existe.");
            }

            var estudianteExiste = await context.Estudiante.AnyAsync(e => e.IdUsuario == estudiante.IdUsuario);
            if (estudianteExiste)
            {
                return BadRequest("Ya existe un registro de estudiante para este usuario.");
            }

            var matriculaExiste = await context.Estudiante.AnyAsync(e => e.Matricula == estudiante.Matricula);
            if (matriculaExiste)
            {
                return BadRequest("La matrícula ya existe.");
            }

            context.Estudiante.Add(estudiante);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetEstudiante", new { id = estudiante.Id }, estudiante);
        }

        // PUT: api/Estudiante/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEstudiante(long id, [FromBody] Estudiante estudiante)
        {
            if (id != estudiante.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var estudianteToUpdate = await context.Estudiante.FindAsync(id);
            if (estudianteToUpdate == null)
            {
                return NotFound("Estudiante no encontrado.");
            }

            if (estudianteToUpdate.IdUsuario != estudiante.IdUsuario)
            {
                var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == estudiante.IdUsuario);
                if (!usuarioExiste)
                {
                    return BadRequest($"El usuario con ID '{estudiante.IdUsuario}' no existe.");
                }
                var estudianteDuplicado = await context.Estudiante.AnyAsync(e => e.IdUsuario == estudiante.IdUsuario && e.Id != id);
                if (estudianteDuplicado)
                {
                    return BadRequest("Ya existe un registro de estudiante para este usuario.");
                }
            }

            var matriculaDuplicada = await context.Estudiante.AnyAsync(e => e.Matricula == estudiante.Matricula && e.Id != id);
            if (matriculaDuplicada)
            {
                return BadRequest("La matrícula ya existe.");
            }

            context.Entry(estudianteToUpdate).CurrentValues.SetValues(estudiante);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Estudiante.AnyAsync(e => e.Id == id))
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
