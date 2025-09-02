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
    public class EncuestaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public EncuestaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Encuesta>>> GetEncuestasActivas()
        {
            return Ok(await context.Encuesta
                .Where(e => e.EsActiva)
                .Include(e => e.TipoEncuesta)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Encuesta>> GetEncuesta(long id)
        {
            var encuesta = await context.Encuesta
                .Include(e => e.TipoEncuesta)
                .FirstOrDefaultAsync(e => e.Id == id && e.EsActiva);

            if (encuesta == null)
            {
                return NotFound("La encuesta no se encontro o no esta activa.");
            }

            return Ok(encuesta);
        }


        [HttpGet("admin/todos")]
        public async Task<ActionResult<IEnumerable<Encuesta>>> GetTodasLasEncuestas()
        {
            return Ok(await context.Encuesta
                .Include(e => e.TipoEncuesta)
                .ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<Encuesta>> PostEncuesta([FromBody] Encuesta encuesta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (encuesta.IdTipoEncuesta.HasValue)
            {
                var tipoEncuestaExiste = await context.TipoEncuesta.AnyAsync(te => te.Id == encuesta.IdTipoEncuesta.Value && !te.IsDeleted);
                if (!tipoEncuestaExiste)
                {
                    return BadRequest($"El tipo de encuesta con ID '{encuesta.IdTipoEncuesta.Value}' no existe o ha sido eliminado.");
                }
            }

            context.Encuesta.Add(encuesta);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetEncuesta", new { id = encuesta.Id }, encuesta);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutEncuesta(long id, [FromBody] Encuesta encuesta)
        {
            if (id != encuesta.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var encuestaToUpdate = await context.Encuesta.FindAsync(id);
            if (encuestaToUpdate == null)
            {
                return NotFound("La encuesta no se encontro.");
            }

            if (encuesta.IdTipoEncuesta.HasValue && encuestaToUpdate.IdTipoEncuesta != encuesta.IdTipoEncuesta)
            {
                var tipoEncuestaExiste = await context.TipoEncuesta.AnyAsync(te => te.Id == encuesta.IdTipoEncuesta.Value && !te.IsDeleted);
                if (!tipoEncuestaExiste)
                {
                    return BadRequest($"El tipo de encuesta con ID '{encuesta.IdTipoEncuesta.Value}' no existe o ha sido eliminado.");
                }
            }

            context.Entry(encuestaToUpdate).CurrentValues.SetValues(encuesta);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EncuestaExists(id))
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

        [HttpPut("{id}/estado/{esActiva}")]
        public async Task<IActionResult> CambiarEstadoEncuesta(long id, bool esActiva)
        {
            var encuesta = await context.Encuesta.FindAsync(id);
            if (encuesta == null)
            {
                return NotFound("Encuesta no encontrada.");
            }

            encuesta.EsActiva = esActiva;
            context.Entry(encuesta).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return Ok($"El estado de la encuesta ha sido cambiado a {(esActiva ? "Activa" : "Inactiva")}.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEncuesta(long id)
        {
            var encuesta = await context.Encuesta.FindAsync(id);
            if (encuesta == null)
            {
                return NotFound("La encuesta no se encontro.");
            }

            encuesta.EsActiva = false;
            context.Entry(encuesta).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool EncuestaExists(long id)
        {
            return context.Encuesta.Any(e => e.Id == id);
        }
    }
}
