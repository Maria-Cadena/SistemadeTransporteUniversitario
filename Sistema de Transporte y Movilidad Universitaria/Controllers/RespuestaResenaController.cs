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
    public class RespuestaResenaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RespuestaResenaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/RespuestaResena
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RespuestaResena>>> GetRespuestasResena()
        {
            return Ok(await context.RespuestaResena.ToListAsync());
        }

        // GET: api/RespuestaResena/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RespuestaResena>> GetRespuestaResena(long id)
        {
            var respuestaResena = await context.RespuestaResena.FindAsync(id);

            if (respuestaResena == null)
            {
                return NotFound("No se encontro la respuesta a la resena.");
            }

            return Ok(respuestaResena);
        }

        // GET: api/RespuestaResena/resena/123
        [HttpGet("resena/{idResena}")]
        public async Task<ActionResult<RespuestaResena>> GetRespuestaPorResena(long idResena)
        {
            var respuestaResena = await context.RespuestaResena
                                                .FirstOrDefaultAsync(rr => rr.IdResena == idResena);

            if (respuestaResena == null)
            {
                return NotFound($"No se encontro una respuesta para la resena con ID '{idResena}'.");
            }

            return Ok(respuestaResena);
        }

        // GET: api/RespuestaResena/usuario/c38c11e7-2b02-46a9-858e-01584c478a3c
        [HttpGet("usuario/{idUsuarioStaff}")]
        public async Task<ActionResult<IEnumerable<RespuestaResena>>> GetRespuestasPorUsuarioStaff(Guid idUsuarioStaff)
        {
            var respuestas = await context.RespuestaResena
                                           .Where(rr => rr.IdUsuarioStaff == idUsuarioStaff)
                                           .ToListAsync();
            if (!respuestas.Any())
            {
                return NotFound($"No se encontraron respuestas creadas por el usuario con ID '{idUsuarioStaff}'.");
            }

            return Ok(respuestas);
        }

        // POST: api/RespuestaResena
        [HttpPost]
        public async Task<ActionResult<RespuestaResena>> PostRespuestaResena([FromBody] RespuestaResena respuestaResena)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validacion de unicidad: una resena solo puede tener una respuesta.
            var respuestaExiste = await context.RespuestaResena.AnyAsync(rr => rr.IdResena == respuestaResena.IdResena);
            if (respuestaExiste)
            {
                return Conflict($"Ya existe una respuesta para la resena con ID '{respuestaResena.IdResena}'.");
            }

            // Validar que la resena y el usuario existan.
            var resenaExiste = await context.Resena.AnyAsync(r => r.Id == respuestaResena.IdResena);
            if (!resenaExiste)
            {
                return BadRequest($"La resena con ID '{respuestaResena.IdResena}' no existe.");
            }
            var usuarioStaffExiste = await context.Usuario.AnyAsync(u => u.Id == respuestaResena.IdUsuarioStaff && u.EsActivo);
            if (!usuarioStaffExiste)
            {
                return BadRequest($"El usuario staff con ID '{respuestaResena.IdUsuarioStaff}' no existe o no esta activo.");
            }

            respuestaResena.FechaRespuesta = DateTime.Now;
            context.RespuestaResena.Add(respuestaResena);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRespuestaResena", new { id = respuestaResena.Id }, respuestaResena);
        }

        // PUT: api/RespuestaResena/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRespuestaResena(long id, [FromBody] RespuestaResena respuestaResena)
        {
            if (id != respuestaResena.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var respuestaToUpdate = await context.RespuestaResena.FindAsync(id);
            if (respuestaToUpdate == null)
            {
                return NotFound("No se encontro la respuesta a la resena para actualizar.");
            }

            // Validar que no se cambien las claves foraneas.
            if (respuestaToUpdate.IdResena != respuestaResena.IdResena ||
                respuestaToUpdate.IdUsuarioStaff != respuestaResena.IdUsuarioStaff)
            {
                return BadRequest("No se permite cambiar la resena o el usuario staff de una respuesta existente.");
            }

            respuestaToUpdate.ComentarioRespuesta = respuestaResena.ComentarioRespuesta;
            context.Entry(respuestaToUpdate).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RespuestaResenaExists(id))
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
        private bool RespuestaResenaExists(long id)
        {
            return context.RespuestaResena.Any(e => e.Id == id);
        }
    }
}
