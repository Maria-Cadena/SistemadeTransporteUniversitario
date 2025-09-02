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
    public class MetodoPagoUsuarioController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public MetodoPagoUsuarioController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/MetodoPagoUsuario
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MetodoPagoUsuario>>> GetMetodosPagoUsuario()
        {
            return Ok(await context.MetodoPagoUsuario.ToListAsync());
        }

        // GET: api/MetodoPagoUsuario/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MetodoPagoUsuario>> GetMetodoPagoUsuario(long id)
        {
            var metodoPagoUsuario = await context.MetodoPagoUsuario.FindAsync(id);

            if (metodoPagoUsuario == null)
            {
                return NotFound("No se encontro el metodo de pago del usuario.");
            }

            return Ok(metodoPagoUsuario);
        }

        // GET: api/MetodoPagoUsuario/usuario/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("usuario/{idUsuario}")]
        public async Task<ActionResult<IEnumerable<MetodoPagoUsuario>>> GetMetodosPagoPorUsuario(Guid idUsuario)
        {
            var metodos = await context.MetodoPagoUsuario
                                        .Where(mpu => mpu.IdUsuario == idUsuario)
                                        .ToListAsync();

            if (!metodos.Any())
            {
                return NotFound($"No se encontraron metodos de pago para el usuario con ID '{idUsuario}'.");
            }

            return Ok(metodos);
        }

        // POST: api/MetodoPagoUsuario
        [HttpPost]
        public async Task<ActionResult<MetodoPagoUsuario>> PostMetodoPagoUsuario([FromBody] MetodoPagoUsuario metodoPagoUsuario)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validar la existencia de las entidades relacionadas.
            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == metodoPagoUsuario.IdUsuario);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{metodoPagoUsuario.IdUsuario}' no existe.");
            }
            var metodoPagoExiste = await context.MetodoPago.AnyAsync(mp => mp.Id == metodoPagoUsuario.IdMetodoPago);
            if (!metodoPagoExiste)
            {
                return BadRequest($"El metodo de pago con ID '{metodoPagoUsuario.IdMetodoPago}' no existe.");
            }

            // Validación de unicidad: un usuario solo puede tener un registro por metodo de pago.
            var registroExiste = await context.MetodoPagoUsuario.AnyAsync(mpu =>
                mpu.IdUsuario == metodoPagoUsuario.IdUsuario &&
                mpu.IdMetodoPago == metodoPagoUsuario.IdMetodoPago);
            if (registroExiste)
            {
                return Conflict("El usuario ya tiene registrado este metodo de pago.");
            }

            context.MetodoPagoUsuario.Add(metodoPagoUsuario);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetMetodoPagoUsuario", new { id = metodoPagoUsuario.Id }, metodoPagoUsuario);
        }

        // PUT: api/MetodoPagoUsuario/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMetodoPagoUsuario(long id, [FromBody] MetodoPagoUsuario metodoPagoUsuario)
        {
            if (id != metodoPagoUsuario.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var metodoToUpdate = await context.MetodoPagoUsuario.FindAsync(id);
            if (metodoToUpdate == null)
            {
                return NotFound("No se encontro el metodo de pago del usuario.");
            }

            // Validar existencia de claves foraneas si se han cambiado.
            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == metodoPagoUsuario.IdUsuario);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{metodoPagoUsuario.IdUsuario}' no existe.");
            }
            var metodoPagoExiste = await context.MetodoPago.AnyAsync(mp => mp.Id == metodoPagoUsuario.IdMetodoPago);
            if (!metodoPagoExiste)
            {
                return BadRequest($"El metodo de pago con ID '{metodoPagoUsuario.IdMetodoPago}' no existe.");
            }

            // Validación de unicidad para la actualización, excluyendo el registro actual.
            var registroDuplicado = await context.MetodoPagoUsuario.AnyAsync(mpu =>
                mpu.IdUsuario == metodoPagoUsuario.IdUsuario &&
                mpu.IdMetodoPago == metodoPagoUsuario.IdMetodoPago &&
                mpu.Id != id);
            if (registroDuplicado)
            {
                return Conflict("El usuario ya tiene registrado este metodo de pago.");
            }

            context.Entry(metodoToUpdate).CurrentValues.SetValues(metodoPagoUsuario);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.MetodoPagoUsuario.AnyAsync(e => e.Id == id))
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
