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
    public class HorarioEspecialController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public HorarioEspecialController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/HorarioEspecial
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HorarioEspecial>>> GetHorariosEspeciales()
        {
            return Ok(await context.HorarioEspecial.ToListAsync());
        }

        // GET: api/HorarioEspecial/5
        [HttpGet("{id}")]
        public async Task<ActionResult<HorarioEspecial>> GetHorarioEspecial(int id)
        {
            var horarioEspecial = await context.HorarioEspecial.FindAsync(id);

            if (horarioEspecial == null)
            {
                return NotFound("Horario especial no encontrado.");
            }

            return Ok(horarioEspecial);
        }

        // POST: api/HorarioEspecial
        [HttpPost]
        public async Task<ActionResult<HorarioEspecial>> PostHorarioEspecial([FromBody] HorarioEspecial horarioEspecial)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == horarioEspecial.IdRuta);
            if (!rutaExiste)
            {
                return BadRequest($"La ruta con ID '{horarioEspecial.IdRuta}' no existe.");
            }

            var horarioExiste = await context.HorarioEspecial.AnyAsync(he =>
                he.IdRuta == horarioEspecial.IdRuta &&
                he.FechaEspecial == horarioEspecial.FechaEspecial &&
                he.HoraSalida == horarioEspecial.HoraSalida);

            if (horarioExiste)
            {
                return BadRequest("Ya existe un horario especial para esta ruta en la misma fecha y hora.");
            }

            context.HorarioEspecial.Add(horarioEspecial);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetHorarioEspecial", new { id = horarioEspecial.Id }, horarioEspecial);
        }

        // PUT: api/HorarioEspecial/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHorarioEspecial(int id, [FromBody] HorarioEspecial horarioEspecial)
        {
            if (id != horarioEspecial.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var horarioToUpdate = await context.HorarioEspecial.FindAsync(id);
            if (horarioToUpdate == null)
            {
                return NotFound("Horario especial no encontrado.");
            }

            if (horarioToUpdate.IdRuta != horarioEspecial.IdRuta)
            {
                var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == horarioEspecial.IdRuta);
                if (!rutaExiste)
                {
                    return BadRequest($"La ruta con ID '{horarioEspecial.IdRuta}' no existe.");
                }
            }

            var horarioDuplicado = await context.HorarioEspecial.AnyAsync(he =>
                he.IdRuta == horarioEspecial.IdRuta &&
                he.FechaEspecial == horarioEspecial.FechaEspecial &&
                he.HoraSalida == horarioEspecial.HoraSalida &&
                he.Id != id);

            if (horarioDuplicado)
            {
                return BadRequest("Ya existe otro horario especial para esta ruta en la misma fecha y hora.");
            }

            context.Entry(horarioToUpdate).CurrentValues.SetValues(horarioEspecial);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.HorarioEspecial.AnyAsync(e => e.Id == id))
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
