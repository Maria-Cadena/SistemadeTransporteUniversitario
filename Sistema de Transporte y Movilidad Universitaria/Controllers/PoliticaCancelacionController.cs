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
    public class PoliticaCancelacionController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public PoliticaCancelacionController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/PoliticaCancelacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PoliticaCancelacion>>> GetPoliticasCancelacion()
        {
            return Ok(await context.PoliticaCancelacion.ToListAsync());
        }

        // GET: api/PoliticaCancelacion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PoliticaCancelacion>> GetPoliticaCancelacion(int id)
        {
            var politica = await context.PoliticaCancelacion.FindAsync(id);

            if (politica == null)
            {
                return NotFound("Política de cancelación no encontrada.");
            }

            return Ok(politica);
        }

        // POST: api/PoliticaCancelacion
        [HttpPost]
        public async Task<ActionResult<PoliticaCancelacion>> PostPoliticaCancelacion([FromBody] PoliticaCancelacion politica)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.PoliticaCancelacion.AnyAsync(p => p.Nombre.ToLower() == politica.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe una política de cancelación con el mismo nombre.");
            }

            context.PoliticaCancelacion.Add(politica);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetPoliticaCancelacion", new { id = politica.Id }, politica);
        }

        // PUT: api/PoliticaCancelacion/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPoliticaCancelacion(int id, [FromBody] PoliticaCancelacion politica)
        {
            if (id != politica.Id)
            {
                return BadRequest("El ID de la política no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var politicaToUpdate = await context.PoliticaCancelacion.FindAsync(id);
            if (politicaToUpdate == null)
            {
                return NotFound("Política de cancelación no encontrada.");
            }

            var nombreDuplicado = await context.PoliticaCancelacion.AnyAsync(p =>
                p.Nombre.ToLower() == politica.Nombre.ToLower() && p.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otra política de cancelación con el mismo nombre.");
            }

            context.Entry(politicaToUpdate).CurrentValues.SetValues(politica);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.PoliticaCancelacion.AnyAsync(e => e.Id == id))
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
