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
    public class AutenticacionController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public AutenticacionController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Autenticacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Autenticacion>>> GetAutenticaciones()
        {
            return Ok(await context.Autenticacion.ToListAsync());
        }

        // GET: api/Autenticacion/5a7f9a1f-4b8c-4c9f-8d2b-6f8e7c1a9b0c
        [HttpGet("{id}")]
        public async Task<ActionResult<Autenticacion>> GetAutenticacion(Guid id)
        {
            var autenticacion = await context.Autenticacion.FindAsync(id);

            if (autenticacion == null)
            {
                return NotFound("Autenticación no encontrada.");
            }

            return Ok(autenticacion);
        }

        // POST: api/Autenticacion
        [HttpPost]
        public async Task<ActionResult<Autenticacion>> PostAutenticacion([FromBody] Autenticacion autenticacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == autenticacion.IdUsuario);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{autenticacion.IdUsuario}' no existe.");
            }

            var autenticacionExiste = await context.Autenticacion.AnyAsync(a => a.IdUsuario == autenticacion.IdUsuario);
            if (autenticacionExiste)
            {
                return BadRequest("Ya existe una autenticación para este usuario.");
            }

            autenticacion.Id = Guid.NewGuid();
            context.Autenticacion.Add(autenticacion);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetAutenticacion", new { id = autenticacion.Id }, autenticacion);
        }

        // PUT: api/Autenticacion/5a7f9a1f-4b8c-4c9f-8d2b-6f8e7c1a9b0c
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAutenticacion(Guid id, [FromBody] Autenticacion autenticacion)
        {
            if (id != autenticacion.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var autenticacionToUpdate = await context.Autenticacion.FindAsync(id);
            if (autenticacionToUpdate == null)
            {
                return NotFound("Autenticación no encontrada.");
            }

            if (autenticacionToUpdate.IdUsuario != autenticacion.IdUsuario)
            {
                var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == autenticacion.IdUsuario);
                if (!usuarioExiste)
                {
                    return BadRequest($"El usuario con ID '{autenticacion.IdUsuario}' no existe.");
                }
                var autenticacionDuplicada = await context.Autenticacion.AnyAsync(a => a.IdUsuario == autenticacion.IdUsuario && a.Id != id);
                if (autenticacionDuplicada)
                {
                    return BadRequest("Ya existe una autenticación para este usuario.");
                }
            }

            context.Entry(autenticacionToUpdate).CurrentValues.SetValues(autenticacion);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Autenticacion.AnyAsync(e => e.Id == id))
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
