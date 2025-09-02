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
    public class EvaluacionDesempenoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public EvaluacionDesempenoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<ActionResult<IEnumerable<EvaluacionDesempeno>>> GetEvaluacionesPorUsuario(Guid idUsuario)
        {
            var evaluaciones = await context.EvaluacionDesempeno
                .Where(ed => ed.IdUsuario == idUsuario)
                .OrderByDescending(ed => ed.FechaEvaluacion)
                .ToListAsync();

            if (!evaluaciones.Any())
            {
                return NotFound($"No se encontraron evaluaciones de desempeño para el usuario con ID '{idUsuario}'.");
            }

            return Ok(evaluaciones);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EvaluacionDesempeno>> GetEvaluacionDesempeno(long id)
        {
            var evaluacion = await context.EvaluacionDesempeno.FindAsync(id);

            if (evaluacion == null)
            {
                return NotFound("Evaluación de desempeño no encontrada.");
            }

            return Ok(evaluacion);
        }

        [HttpPost]
        public async Task<ActionResult<EvaluacionDesempeno>> PostEvaluacionDesempeno([FromBody] EvaluacionDesempeno evaluacionDesempeno)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await context.Usuario.AnyAsync(u => u.Id == evaluacionDesempeno.IdUsuario && u.EsActivo))
            {
                return BadRequest($"El usuario con ID '{evaluacionDesempeno.IdUsuario}' no existe o no esta activo.");
            }

            context.EvaluacionDesempeno.Add(evaluacionDesempeno);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetEvaluacionDesempeno", new { id = evaluacionDesempeno.Id }, evaluacionDesempeno);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutEvaluacionDesempeno(long id, [FromBody] EvaluacionDesempeno evaluacionDesempeno)
        {
            if (id != evaluacionDesempeno.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var evaluacionToUpdate = await context.EvaluacionDesempeno.FindAsync(id);
            if (evaluacionToUpdate == null)
            {
                return NotFound("Evaluación de desempeño no encontrada.");
            }

            if (evaluacionDesempeno.IdUsuario != evaluacionToUpdate.IdUsuario)
            {
                return BadRequest("No se puede cambiar el usuario de una evaluacion existente.");
            }

            context.Entry(evaluacionToUpdate).CurrentValues.SetValues(evaluacionDesempeno);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EvaluacionDesempenoExists(id))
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
        private bool EvaluacionDesempenoExists(long id)
        {
            return context.EvaluacionDesempeno.Any(e => e.Id == id);
        }
    }
}
