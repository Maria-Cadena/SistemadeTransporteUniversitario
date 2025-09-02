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
    public class UsuarioTipoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public UsuarioTipoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/UsuarioTipo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioTipo>>> GetUsuarioTipos()
        {
            return Ok(await context.UsuarioTipo.ToListAsync());
        }

        // GET: api/UsuarioTipo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioTipo>> GetUsuarioTipo(int id)
        {
            var usuarioTipo = await context.UsuarioTipo.FindAsync(id);

            if (usuarioTipo == null)
            {
                return NotFound("Asignación de tipo de usuario no encontrada.");
            }

            return Ok(usuarioTipo);
        }

        // POST: api/UsuarioTipo
        [HttpPost]
        public async Task<ActionResult<UsuarioTipo>> PostUsuarioTipo([FromBody] UsuarioTipo usuarioTipo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == usuarioTipo.IdUsuario);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{usuarioTipo.IdUsuario}' no existe.");
            }

            var tipoUsuarioExiste = await context.TipoUsuario.AnyAsync(t => t.Id == usuarioTipo.IdTipoUsuario);
            if (!tipoUsuarioExiste)
            {
                return BadRequest($"El tipo de usuario con ID '{usuarioTipo.IdTipoUsuario}' no existe.");
            }

            var asignacionExiste = await context.UsuarioTipo.AnyAsync(ut =>
                ut.IdUsuario == usuarioTipo.IdUsuario && ut.IdTipoUsuario == usuarioTipo.IdTipoUsuario);
            if (asignacionExiste)
            {
                return BadRequest("Esta asignación de tipo de usuario ya existe para este usuario.");
            }

            context.UsuarioTipo.Add(usuarioTipo);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetUsuarioTipo", new { id = usuarioTipo.Id }, usuarioTipo);
        }

        // PUT: api/UsuarioTipo/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuarioTipo(int id, [FromBody] UsuarioTipo usuarioTipo)
        {
            if (id != usuarioTipo.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioTipoToUpdate = await context.UsuarioTipo.FindAsync(id);
            if (usuarioTipoToUpdate == null)
            {
                return NotFound("Asignación de tipo de usuario no encontrada.");
            }

            if (usuarioTipoToUpdate.IdUsuario != usuarioTipo.IdUsuario)
            {
                var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == usuarioTipo.IdUsuario);
                if (!usuarioExiste)
                {
                    return BadRequest($"El usuario con ID '{usuarioTipo.IdUsuario}' no existe.");
                }
            }

            if (usuarioTipoToUpdate.IdTipoUsuario != usuarioTipo.IdTipoUsuario)
            {
                var tipoUsuarioExiste = await context.TipoUsuario.AnyAsync(t => t.Id == usuarioTipo.IdTipoUsuario);
                if (!tipoUsuarioExiste)
                {
                    return BadRequest($"El tipo de usuario con ID '{usuarioTipo.IdTipoUsuario}' no existe.");
                }
            }

            var asignacionDuplicada = await context.UsuarioTipo.AnyAsync(ut =>
                ut.IdUsuario == usuarioTipo.IdUsuario &&
                ut.IdTipoUsuario == usuarioTipo.IdTipoUsuario &&
                ut.Id != id);

            if (asignacionDuplicada)
            {
                return BadRequest("Esta asignación de tipo de usuario ya existe.");
            }

            context.Entry(usuarioTipoToUpdate).CurrentValues.SetValues(usuarioTipo);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.UsuarioTipo.AnyAsync(e => e.Id == id))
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
