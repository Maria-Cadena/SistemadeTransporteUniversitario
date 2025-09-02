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
    public class UsuarioRolController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public UsuarioRolController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/UsuarioRol
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioRol>>> GetUsuarioRoles()
        {
            return Ok(await context.UsuarioRol.ToListAsync());
        }

        // GET: api/UsuarioRol/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioRol>> GetUsuarioRol(int id)
        {
            var usuarioRol = await context.UsuarioRol.FindAsync(id);

            if (usuarioRol == null)
            {
                return NotFound("Asignación de rol de usuario no encontrada.");
            }

            return Ok(usuarioRol);
        }

        // POST: api/UsuarioRol
        [HttpPost]
        public async Task<ActionResult<UsuarioRol>> PostUsuarioRol([FromBody] UsuarioRol usuarioRol)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == usuarioRol.IdUsuario);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{usuarioRol.IdUsuario}' no existe.");
            }

            var rolExiste = await context.Rol.AnyAsync(r => r.Id == usuarioRol.IdRol);
            if (!rolExiste)
            {
                return BadRequest($"El rol con ID '{usuarioRol.IdRol}' no existe.");
            }

            var asignacionExiste = await context.UsuarioRol.AnyAsync(ur =>
                ur.IdUsuario == usuarioRol.IdUsuario && ur.IdRol == usuarioRol.IdRol);
            if (asignacionExiste)
            {
                return BadRequest("Esta asignación de rol ya existe para este usuario.");
            }

            context.UsuarioRol.Add(usuarioRol);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetUsuarioRol", new { id = usuarioRol.Id }, usuarioRol);
        }

        // PUT: api/UsuarioRol/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuarioRol(int id, [FromBody] UsuarioRol usuarioRol)
        {
            if (id != usuarioRol.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioRolToUpdate = await context.UsuarioRol.FindAsync(id);
            if (usuarioRolToUpdate == null)
            {
                return NotFound("Asignación de rol de usuario no encontrada.");
            }

            if (usuarioRolToUpdate.IdUsuario != usuarioRol.IdUsuario)
            {
                var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == usuarioRol.IdUsuario);
                if (!usuarioExiste)
                {
                    return BadRequest($"El usuario con ID '{usuarioRol.IdUsuario}' no existe.");
                }
            }

            if (usuarioRolToUpdate.IdRol != usuarioRol.IdRol)
            {
                var rolExiste = await context.Rol.AnyAsync(r => r.Id == usuarioRol.IdRol);
                if (!rolExiste)
                {
                    return BadRequest($"El rol con ID '{usuarioRol.IdRol}' no existe.");
                }
            }

            var asignacionDuplicada = await context.UsuarioRol.AnyAsync(ur =>
                ur.IdUsuario == usuarioRol.IdUsuario &&
                ur.IdRol == usuarioRol.IdRol &&
                ur.Id != id);

            if (asignacionDuplicada)
            {
                return BadRequest("Esta asignación de rol ya existe.");
            }

            context.Entry(usuarioRolToUpdate).CurrentValues.SetValues(usuarioRol);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.UsuarioRol.AnyAsync(e => e.Id == id))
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
