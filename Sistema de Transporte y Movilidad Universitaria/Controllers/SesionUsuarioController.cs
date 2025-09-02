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
    public class SesionUsuarioController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public SesionUsuarioController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/SesionUsuario
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SesionUsuario>>> GetSesionesUsuario()
        {
            return Ok(await context.SesionUsuario.ToListAsync());
        }

        // GET: api/SesionUsuario/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SesionUsuario>> GetSesionUsuario(long id)
        {
            var sesionUsuario = await context.SesionUsuario.FindAsync(id);

            if (sesionUsuario == null)
            {
                return NotFound("Sesión de usuario no encontrada.");
            }

            return Ok(sesionUsuario);
        }

        // POST: api/SesionUsuario
        [HttpPost]
        public async Task<ActionResult<SesionUsuario>> PostSesionUsuario([FromBody] SesionUsuario sesionUsuario)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == sesionUsuario.IdUsuario);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{sesionUsuario.IdUsuario}' no existe.");
            }

            var tokenExiste = await context.SesionUsuario.AnyAsync(s => s.TokenSesion == sesionUsuario.TokenSesion);
            if (tokenExiste)
            {
                return BadRequest("El token de sesión ya existe.");
            }

            context.SesionUsuario.Add(sesionUsuario);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetSesionUsuario", new { id = sesionUsuario.Id }, sesionUsuario);
        }

        // PUT: api/SesionUsuario/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSesionUsuario(long id, [FromBody] SesionUsuario sesionUsuario)
        {
            if (id != sesionUsuario.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var sesionToUpdate = await context.SesionUsuario.FindAsync(id);
            if (sesionToUpdate == null)
            {
                return NotFound("Sesión de usuario no encontrada.");
            }

            if (sesionToUpdate.IdUsuario != sesionUsuario.IdUsuario)
            {
                var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == sesionUsuario.IdUsuario);
                if (!usuarioExiste)
                {
                    return BadRequest($"El usuario con ID '{sesionUsuario.IdUsuario}' no existe.");
                }
            }

            var tokenDuplicado = await context.SesionUsuario.AnyAsync(s =>
                s.TokenSesion == sesionUsuario.TokenSesion && s.Id != id);

            if (tokenDuplicado)
            {
                return BadRequest("El token de sesión ya existe.");
            }

            context.Entry(sesionToUpdate).CurrentValues.SetValues(sesionUsuario);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.SesionUsuario.AnyAsync(e => e.Id == id))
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
