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
    public class CondicionClimaticaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CondicionClimaticaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/CondicionClimatica
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CondicionClimatica>>> GetCondicionesClimaticas()
        {
            return Ok(await context.CondicionClimatica.ToListAsync());
        }

        // GET: api/CondicionClimatica/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CondicionClimatica>> GetCondicionClimatica(int id)
        {
            var condicionClimatica = await context.CondicionClimatica.FindAsync(id);

            if (condicionClimatica == null)
            {
                return NotFound("Condición climática no encontrada.");
            }

            return Ok(condicionClimatica);
        }

        // POST: api/CondicionClimatica
        [HttpPost]
        public async Task<ActionResult<CondicionClimatica>> PostCondicionClimatica([FromBody] CondicionClimatica condicionClimatica)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var descripcionExiste = await context.CondicionClimatica.AnyAsync(cc => cc.DescripcionClima.ToLower() == condicionClimatica.DescripcionClima.ToLower());
            if (descripcionExiste)
            {
                return BadRequest("Ya existe una condición climática con la misma descripción.");
            }

            context.CondicionClimatica.Add(condicionClimatica);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCondicionClimatica", new { id = condicionClimatica.Id }, condicionClimatica);
        }

        // PUT: api/CondicionClimatica/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCondicionClimatica(int id, [FromBody] CondicionClimatica condicionClimatica)
        {
            if (id != condicionClimatica.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var condicionToUpdate = await context.CondicionClimatica.FindAsync(id);
            if (condicionToUpdate == null)
            {
                return NotFound("Condición climática no encontrada.");
            }

            var descripcionDuplicada = await context.CondicionClimatica.AnyAsync(cc =>
                cc.DescripcionClima.ToLower() == condicionClimatica.DescripcionClima.ToLower() && cc.Id != id);

            if (descripcionDuplicada)
            {
                return BadRequest("Ya existe otra condición climática con la misma descripción.");
            }

            context.Entry(condicionToUpdate).CurrentValues.SetValues(condicionClimatica);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.CondicionClimatica.AnyAsync(e => e.Id == id))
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
