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
    public class ResenaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ResenaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Resena
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Resena>>> GetResenas()
        {
            return Ok(await context.Resena.Where(r => !r.IsDeleted).ToListAsync());
        }

        // GET: api/Resena/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Resena>> GetResena(long id)
        {
            var resena = await context.Resena.FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted);

            if (resena == null)
            {
                return NotFound("No se encontro la reseña o ha sido eliminada.");
            }

            return Ok(resena);
        }

        // GET: api/Resena/usuario/c38c11e7-2b02-46a9-858e-01584c478a3c
        [HttpGet("usuario/{idUsuario}")]
        public async Task<ActionResult<IEnumerable<Resena>>> GetResenasPorUsuario(Guid idUsuario)
        {
            var resenas = await context.Resena
                                        .Where(r => r.IdUsuario == idUsuario && !r.IsDeleted)
                                        .ToListAsync();

            if (!resenas.Any())
            {
                return NotFound($"No se encontraron reseñas para el usuario con ID '{idUsuario}'.");
            }

            return Ok(resenas);
        }

        // GET: api/Resena/referencia/12345
        [HttpGet("referencia/{referenciaId}")]
        public async Task<ActionResult<IEnumerable<Resena>>> GetResenasPorReferencia(long referenciaId)
        {
            var resenas = await context.Resena
                                        .Where(r => r.ReferenciaId == referenciaId && !r.IsDeleted)
                                        .ToListAsync();

            if (!resenas.Any())
            {
                return NotFound($"No se encontraron reseñas para la referencia con ID '{referenciaId}'.");
            }

            return Ok(resenas);
        }

        // GET: api/Resena/tipo/1
        [HttpGet("tipo/{idTipoResena}")]
        public async Task<ActionResult<IEnumerable<Resena>>> GetResenasPorTipo(int idTipoResena)
        {
            var resenas = await context.Resena
                                        .Where(r => r.IdTipoResena == idTipoResena && !r.IsDeleted)
                                        .ToListAsync();

            if (!resenas.Any())
            {
                return NotFound($"No se encontraron reseñas para el tipo con ID '{idTipoResena}'.");
            }

            return Ok(resenas);
        }

        // POST: api/Resena
        [HttpPost]
        public async Task<ActionResult<Resena>> PostResena([FromBody] Resena resena)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validar que el usuario y el tipo de reseña existan y no estén eliminados.
            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == resena.IdUsuario && !u.EsActivo);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{resena.IdUsuario}' no existe o ha sido eliminado.");
            }
            var tipoResenaExiste = await context.TipoResena.AnyAsync(tr => tr.Id == resena.IdTipoResena && !tr.IsDeleted);
            if (!tipoResenaExiste)
            {
                return BadRequest($"El tipo de reseña con ID '{resena.Id}' no existe o ha sido eliminado.");
            }

            context.Resena.Add(resena);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetResena", new { id = resena.Id }, resena);
        }

        // PUT: api/Resena/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutResena(long id, [FromBody] Resena resena)
        {
            if (id != resena.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resenaToUpdate = await context.Resena.FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted);
            if (resenaToUpdate == null)
            {
                return NotFound("No se encontro la reseña o ha sido eliminada.");
            }

            // Validar que las claves foráneas no cambien después de la creación.
            if (resenaToUpdate.IdUsuario != resena.IdUsuario ||
                resenaToUpdate.IdTipoResena != resena.IdTipoResena ||
                resenaToUpdate.ReferenciaId != resena.ReferenciaId)
            {
                return BadRequest("No se permite cambiar el usuario, tipo de reseña o la referencia de una reseña existente.");
            }

            resenaToUpdate.CalificacionEstrellas = resena.CalificacionEstrellas;
            resenaToUpdate.Comentario = resena.Comentario;

            context.Entry(resenaToUpdate).State = EntityState.Modified;
            context.Entry(resenaToUpdate).Property(r => r.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ResenaExists(id))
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

        // DELETE: api/Resena/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResena(long id)
        {
            var resena = await context.Resena.FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted);
            if (resena == null)
            {
                return NotFound("No se encontro la reseña o ya ha sido eliminada.");
            }

            resena.IsDeleted = true;
            context.Entry(resena).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool ResenaExists(long id)
        {
            return context.Resena.Any(e => e.Id == id && !e.IsDeleted);
        }
    }
}
