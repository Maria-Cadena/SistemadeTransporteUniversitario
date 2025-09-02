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
    public class HorarioExcepcionController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public HorarioExcepcionController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/HorarioExcepcion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HorarioExcepcion>>> GetHorariosExcepcion()
        {
            return Ok(await context.HorarioExcepcion.ToListAsync());
        }

        // GET: api/HorarioExcepcion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<HorarioExcepcion>> GetHorarioExcepcion(long id)
        {
            var horarioExcepcion = await context.HorarioExcepcion.FindAsync(id);

            if (horarioExcepcion == null)
            {
                return NotFound("Horario de excepción no encontrado.");
            }

            return Ok(horarioExcepcion);
        }

        // POST: api/HorarioExcepcion
        [HttpPost]
        public async Task<ActionResult<HorarioExcepcion>> PostHorarioExcepcion([FromBody] HorarioExcepcion horarioExcepcion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var horarioExiste = await context.HorarioRecurrente.AnyAsync(hr => hr.Id == horarioExcepcion.IdHorario);
            if (!horarioExiste)
            {
                return BadRequest($"El horario recurrente con ID '{horarioExcepcion.IdHorario}' no existe.");
            }

            var excepcionExiste = await context.HorarioExcepcion.AnyAsync(he =>
                he.IdHorario == horarioExcepcion.IdHorario &&
                he.FechaExcepcion.Date == horarioExcepcion.FechaExcepcion.Date);

            if (excepcionExiste)
            {
                return BadRequest("Ya existe una excepción para este horario en la fecha especificada.");
            }

            context.HorarioExcepcion.Add(horarioExcepcion);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetHorarioExcepcion", new { id = horarioExcepcion.Id }, horarioExcepcion);
        }

        // PUT: api/HorarioExcepcion/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHorarioExcepcion(long id, [FromBody] HorarioExcepcion horarioExcepcion)
        {
            if (id != horarioExcepcion.Id)
            {
                return BadRequest("El ID del horario no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var excepcionToUpdate = await context.HorarioExcepcion.FindAsync(id);
            if (excepcionToUpdate == null)
            {
                return NotFound("Horario de excepción no encontrado.");
            }

            if (excepcionToUpdate.IdHorario != horarioExcepcion.IdHorario)
            {
                var horarioExiste = await context.HorarioRecurrente.AnyAsync(hr => hr.Id == horarioExcepcion.IdHorario);
                if (!horarioExiste)
                {
                    return BadRequest($"El horario recurrente con ID '{horarioExcepcion.IdHorario}' no existe.");
                }
            }

            var excepcionDuplicada = await context.HorarioExcepcion.AnyAsync(he =>
                he.IdHorario == horarioExcepcion.IdHorario &&
                he.FechaExcepcion.Date == horarioExcepcion.FechaExcepcion.Date &&
                he.Id != id);

            if (excepcionDuplicada)
            {
                return BadRequest("Ya existe otra excepción para este horario en la fecha especificada.");
            }

            context.Entry(excepcionToUpdate).CurrentValues.SetValues(horarioExcepcion);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.HorarioExcepcion.AnyAsync(e => e.Id == id))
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
