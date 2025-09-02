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
    public class CalificacionCriterioController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CalificacionCriterioController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("resena/{idResena}")]
        public async Task<ActionResult<IEnumerable<CalificacionCriterio>>> GetCalificacionesPorResena(long idResena)
        {
            var calificaciones = await context.CalificacionCriterio
                                               .Where(cc => cc.IdResena == idResena)
                                               .Include(cc => cc.CriterioCalificacion)
                                               .ToListAsync();

            if (!calificaciones.Any())
            {
                return NotFound($"No se encontraron calificaciones para la reseña con ID '{idResena}'.");
            }

            return Ok(calificaciones);
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<CalificacionCriterio>>> GetTodasLasCalificaciones()
        {
            return Ok(await context.CalificacionCriterio.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CalificacionCriterio>> GetCalificacion(long id)
        {
            var calificacion = await context.CalificacionCriterio.FindAsync(id);

            if (calificacion == null)
            {
                return NotFound("No se encontro la calificacion.");
            }

            return Ok(calificacion);
        }

        [HttpPost]
        public async Task<ActionResult<CalificacionCriterio>> PostCalificacionCriterio([FromBody] CalificacionCriterio calificacionCriterio)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resenaExiste = await context.Resena.AnyAsync(r => r.Id == calificacionCriterio.IdResena);
            if (!resenaExiste)
            {
                return BadRequest($"La reseña con ID '{calificacionCriterio.IdResena}' no existe.");
            }

            var criterioExiste = await context.CriterioCalificacion.AnyAsync(c => c.Id == calificacionCriterio.IdCriterio);
            if (!criterioExiste)
            {
                return BadRequest($"El criterio con ID '{calificacionCriterio.IdCriterio}' no existe.");
            }

            var calificacionDuplicada = await context.CalificacionCriterio.AnyAsync(cc =>
                cc.IdResena == calificacionCriterio.IdResena && cc.IdCriterio == calificacionCriterio.IdCriterio);

            if (calificacionDuplicada)
            {
                return Conflict("Ya existe una calificacion para este criterio en esta resena.");
            }

            context.CalificacionCriterio.Add(calificacionCriterio);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCalificacion", new { id = calificacionCriterio.Id }, calificacionCriterio);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCalificacionCriterio(long id, [FromBody] CalificacionCriterio calificacionCriterio)
        {
            if (id != calificacionCriterio.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var calificacionToUpdate = await context.CalificacionCriterio.FindAsync(id);
            if (calificacionToUpdate == null)
            {
                return NotFound("No se encontro la calificacion para actualizar.");
            }

            if (calificacionToUpdate.IdResena != calificacionCriterio.IdResena ||
                calificacionToUpdate.IdCriterio != calificacionCriterio.IdCriterio)
            {
                return BadRequest("No se permite cambiar la resena o el criterio de una calificacion existente.");
            }

            calificacionToUpdate.CalificacionValor = calificacionCriterio.CalificacionValor;
            context.Entry(calificacionToUpdate).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CalificacionCriterioExists(id))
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
        private bool CalificacionCriterioExists(long id)
        {
            return context.CalificacionCriterio.Any(e => e.Id == id);
        }
    }
}
