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
    public class DocenteController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public DocenteController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Docente
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Docente>>> GetDocentes()
        {
            return Ok(await context.Docente.ToListAsync());
        }

        // GET: api/Docente/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Docente>> GetDocente(long id)
        {
            var docente = await context.Docente.FindAsync(id);

            if (docente == null)
            {
                return NotFound("Docente no encontrado.");
            }

            return Ok(docente);
        }

        // POST: api/Docente
        [HttpPost]
        public async Task<ActionResult<Docente>> PostDocente([FromBody] Docente docente)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == docente.IdUsuario);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{docente.IdUsuario}' no existe.");
            }

            var docenteExiste = await context.Docente.AnyAsync(d => d.IdUsuario == docente.IdUsuario);
            if (docenteExiste)
            {
                return BadRequest("Ya existe un registro de docente para este usuario.");
            }

            var numeroEmpleadoExiste = await context.Docente.AnyAsync(d => d.NumeroEmpleado == docente.NumeroEmpleado);
            if (numeroEmpleadoExiste)
            {
                return BadRequest("El número de empleado ya existe.");
            }

            context.Docente.Add(docente);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetDocente", new { id = docente.Id }, docente);
        }

        // PUT: api/Docente/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDocente(long id, [FromBody] Docente docente)
        {
            if (id != docente.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var docenteToUpdate = await context.Docente.FindAsync(id);
            if (docenteToUpdate == null)
            {
                return NotFound("Docente no encontrado.");
            }

            if (docenteToUpdate.IdUsuario != docente.IdUsuario)
            {
                var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == docente.IdUsuario);
                if (!usuarioExiste)
                {
                    return BadRequest($"El usuario con ID '{docente.IdUsuario}' no existe.");
                }
                var docenteDuplicado = await context.Docente.AnyAsync(d => d.IdUsuario == docente.IdUsuario && d.Id != id);
                if (docenteDuplicado)
                {
                    return BadRequest("Ya existe un registro de docente para este usuario.");
                }
            }

            var numeroEmpleadoDuplicado = await context.Docente.AnyAsync(d => d.NumeroEmpleado == docente.NumeroEmpleado && d.Id != id);
            if (numeroEmpleadoDuplicado)
            {
                return BadRequest("El número de empleado ya existe.");
            }

            context.Entry(docenteToUpdate).CurrentValues.SetValues(docente);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Docente.AnyAsync(e => e.Id == id))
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
