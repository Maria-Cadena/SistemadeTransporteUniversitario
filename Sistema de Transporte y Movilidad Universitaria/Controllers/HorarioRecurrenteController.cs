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
    public class HorarioRecurrenteController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public HorarioRecurrenteController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/HorarioRecurrente
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HorarioRecurrente>>> GetHorariosRecurrentes()
        {
            return Ok(await context.HorarioRecurrente.ToListAsync());
        }

        // GET: api/HorarioRecurrente/5
        [HttpGet("{id}")]
        public async Task<ActionResult<HorarioRecurrente>> GetHorarioRecurrente(int id)
        {
            var horario = await context.HorarioRecurrente.FindAsync(id);

            if (horario == null)
            {
                return NotFound("Horario recurrente no encontrado.");
            }

            return Ok(horario);
        }

        // POST: api/HorarioRecurrente
        [HttpPost]
        public async Task<ActionResult<HorarioRecurrente>> PostHorarioRecurrente([FromBody] HorarioRecurrente horario)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == horario.IdRuta);
            if (!rutaExiste)
            {
                return BadRequest($"La ruta con ID '{horario.IdRuta}' no existe.");
            }

            var horarioExiste = await context.HorarioRecurrente.AnyAsync(hr =>
                hr.IdRuta == horario.IdRuta &&
                hr.HoraSalida == horario.HoraSalida &&
                hr.DiasSemana == horario.DiasSemana);

            if (horarioExiste)
            {
                return BadRequest("Ya existe un horario recurrente con la misma ruta, hora de salida y días de la semana.");
            }

            context.HorarioRecurrente.Add(horario);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetHorarioRecurrente", new { id = horario.Id }, horario);
        }

        // PUT: api/HorarioRecurrente/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHorarioRecurrente(int id, [FromBody] HorarioRecurrente horario)
        {
            if (id != horario.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var horarioToUpdate = await context.HorarioRecurrente.FindAsync(id);
            if (horarioToUpdate == null)
            {
                return NotFound("Horario recurrente no encontrado.");
            }

            if (horarioToUpdate.IdRuta != horario.IdRuta)
            {
                var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == horario.IdRuta);
                if (!rutaExiste)
                {
                    return BadRequest($"La ruta con ID '{horario.IdRuta}' no existe.");
                }
            }

            var horarioDuplicado = await context.HorarioRecurrente.AnyAsync(hr =>
                hr.IdRuta == horario.IdRuta &&
                hr.HoraSalida == horario.HoraSalida &&
                hr.DiasSemana == horario.DiasSemana &&
                hr.Id != id);

            if (horarioDuplicado)
            {
                return BadRequest("Ya existe otro horario recurrente con la misma ruta, hora de salida y días de la semana.");
            }

            context.Entry(horarioToUpdate).CurrentValues.SetValues(horario);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.HorarioRecurrente.AnyAsync(e => e.Id == id))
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
