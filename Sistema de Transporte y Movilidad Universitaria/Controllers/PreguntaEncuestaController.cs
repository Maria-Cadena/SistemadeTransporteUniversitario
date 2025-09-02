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
    public class PreguntaEncuestaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public PreguntaEncuestaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PreguntaEncuesta>>> GetPreguntasActivas()
        {
            return Ok(await context.PreguntaEncuesta
                .Where(p => p.EsActiva)
                .Include(p => p.Encuesta)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PreguntaEncuesta>> GetPreguntaEncuesta(long id)
        {
            var pregunta = await context.PreguntaEncuesta
                .Include(p => p.Encuesta)
                .FirstOrDefaultAsync(p => p.Id == id && p.EsActiva);

            if (pregunta == null)
            {
                return NotFound("La pregunta no se encontro o no esta activa.");
            }

            return Ok(pregunta);
        }

        [HttpGet("encuesta/{idEncuesta}")]
        public async Task<ActionResult<IEnumerable<PreguntaEncuesta>>> GetPreguntasPorEncuesta(long idEncuesta)
        {
            var preguntas = await context.PreguntaEncuesta
                .Where(p => p.IdEncuesta == idEncuesta && p.EsActiva)
                .Include(p => p.Encuesta)
                .ToListAsync();

            if (!preguntas.Any())
            {
                return NotFound($"No se encontraron preguntas activas para la encuesta con ID '{idEncuesta}'.");
            }

            return Ok(preguntas);
        }

        [HttpGet("admin/todos")]
        public async Task<ActionResult<IEnumerable<PreguntaEncuesta>>> GetTodasLasPreguntas()
        {
            return Ok(await context.PreguntaEncuesta.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<PreguntaEncuesta>> PostPreguntaEncuesta([FromBody] PreguntaEncuesta preguntaEncuesta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var encuestaExiste = await context.Encuesta.AnyAsync(e => e.Id == preguntaEncuesta.IdEncuesta && e.EsActiva);
            if (!encuestaExiste)
            {
                return BadRequest($"La encuesta con ID '{preguntaEncuesta.IdEncuesta}' no existe o no esta activa.");
            }

            context.PreguntaEncuesta.Add(preguntaEncuesta);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetPreguntaEncuesta", new { id = preguntaEncuesta.Id }, preguntaEncuesta);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutPreguntaEncuesta(long id, [FromBody] PreguntaEncuesta preguntaEncuesta)
        {
            if (id != preguntaEncuesta.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var preguntaToUpdate = await context.PreguntaEncuesta.FirstOrDefaultAsync(p => p.Id == id && p.EsActiva);
            if (preguntaToUpdate == null)
            {
                return NotFound("La pregunta no se encontro o no esta activa.");
            }

            var encuestaExiste = await context.Encuesta.AnyAsync(e => e.Id == preguntaEncuesta.IdEncuesta && e.EsActiva);
            if (!encuestaExiste)
            {
                return BadRequest($"La encuesta con ID '{preguntaEncuesta.IdEncuesta}' no existe o no esta activa.");
            }

            context.Entry(preguntaToUpdate).CurrentValues.SetValues(preguntaEncuesta);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PreguntaEncuestaExists(id))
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePreguntaEncuesta(long id)
        {
            var pregunta = await context.PreguntaEncuesta.FirstOrDefaultAsync(p => p.Id == id && p.EsActiva);
            if (pregunta == null)
            {
                return NotFound("La pregunta no se encontro o no esta activa.");
            }

            pregunta.EsActiva = false;
            context.Entry(pregunta).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool PreguntaEncuestaExists(long id)
        {
            return context.PreguntaEncuesta.Any(e => e.Id == id);
        }
    }
}
