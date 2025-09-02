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
    public class SuscripcionRutaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public SuscripcionRutaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/SuscripcionRuta
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SuscripcionRuta>>> GetSuscripciones()
        {
            return Ok(await context.SuscripcionRuta.ToListAsync());
        }

        // GET: api/SuscripcionRuta/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SuscripcionRuta>> GetSuscripcion(long id)
        {
            var suscripcion = await context.SuscripcionRuta.FindAsync(id);

            if (suscripcion == null)
            {
                return NotFound("Suscripción no encontrada.");
            }

            return Ok(suscripcion);
        }

        // GET: api/SuscripcionRuta/usuario/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("usuario/{idUsuario}")]
        public async Task<ActionResult<IEnumerable<SuscripcionRuta>>> GetSuscripcionesPorUsuario(Guid idUsuario)
        {
            var suscripciones = await context.SuscripcionRuta
                                              .Where(s => s.IdUsuario == idUsuario)
                                              .ToListAsync();

            if (!suscripciones.Any())
            {
                return NotFound($"No se encontraron suscripciones para el usuario con ID '{idUsuario}'.");
            }

            return Ok(suscripciones);
        }

        // GET: api/SuscripcionRuta/ruta/1
        [HttpGet("ruta/{idRuta}")]
        public async Task<ActionResult<IEnumerable<SuscripcionRuta>>> GetSuscripcionesPorRuta(int idRuta)
        {
            var suscripciones = await context.SuscripcionRuta
                                              .Where(s => s.IdRuta == idRuta)
                                              .ToListAsync();

            if (!suscripciones.Any())
            {
                return NotFound($"No se encontraron suscripciones para la ruta con ID '{idRuta}'.");
            }

            return Ok(suscripciones);
        }

        // POST: api/SuscripcionRuta
        [HttpPost]
        public async Task<ActionResult<SuscripcionRuta>> PostSuscripcion([FromBody] SuscripcionRuta suscripcion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == suscripcion.IdUsuario);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{suscripcion.IdUsuario}' no existe.");
            }

            var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == suscripcion.IdRuta);
            if (!rutaExiste)
            {
                return BadRequest($"La ruta con ID '{suscripcion.IdRuta}' no existe.");
            }

            var suscripcionYaExiste = await context.SuscripcionRuta.AnyAsync(s =>
                s.IdUsuario == suscripcion.IdUsuario && s.IdRuta == suscripcion.IdRuta);

            if (suscripcionYaExiste)
            {
                return BadRequest("El usuario ya está suscrito a esta ruta.");
            }

            context.SuscripcionRuta.Add(suscripcion);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetSuscripcion", new { id = suscripcion.Id }, suscripcion);
        }

        // PUT: api/SuscripcionRuta/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSuscripcion(long id, [FromBody] SuscripcionRuta suscripcion)
        {
            if (id != suscripcion.Id)
            {
                return BadRequest("El ID de la suscripción no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var suscripcionToUpdate = await context.SuscripcionRuta.FindAsync(id);
            if (suscripcionToUpdate == null)
            {
                return NotFound("Suscripción no encontrada.");
            }

            if (suscripcionToUpdate.IdUsuario != suscripcion.IdUsuario)
            {
                var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == suscripcion.IdUsuario);
                if (!usuarioExiste)
                {
                    return BadRequest($"El usuario con ID '{suscripcion.IdUsuario}' no existe.");
                }
            }

            if (suscripcionToUpdate.IdRuta != suscripcion.IdRuta)
            {
                var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == suscripcion.IdRuta);
                if (!rutaExiste)
                {
                    return BadRequest($"La ruta con ID '{suscripcion.IdRuta}' no existe.");
                }
            }

            var suscripcionDuplicada = await context.SuscripcionRuta.AnyAsync(s =>
                s.IdUsuario == suscripcion.IdUsuario && s.IdRuta == suscripcion.IdRuta && s.Id != id);

            if (suscripcionDuplicada)
            {
                return BadRequest("El usuario ya está suscrito a esta ruta.");
            }

            context.Entry(suscripcionToUpdate).CurrentValues.SetValues(suscripcion);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.SuscripcionRuta.AnyAsync(e => e.Id == id))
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
