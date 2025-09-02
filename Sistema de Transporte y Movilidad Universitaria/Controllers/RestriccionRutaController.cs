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
    public class RestriccionRutaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RestriccionRutaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/RestriccionRuta
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RestriccionRuta>>> GetRestriccionesRuta()
        {
            return Ok(await context.RestriccionRuta.ToListAsync());
        }

        // GET: api/RestriccionRuta/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RestriccionRuta>> GetRestriccionRuta(long id)
        {
            var restriccion = await context.RestriccionRuta.FindAsync(id);

            if (restriccion == null)
            {
                return NotFound("Restricción de ruta no encontrada.");
            }

            return Ok(restriccion);
        }

        // POST: api/RestriccionRuta
        [HttpPost]
        public async Task<ActionResult<RestriccionRuta>> PostRestriccionRuta([FromBody] RestriccionRuta restriccionRuta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == restriccionRuta.IdRuta);
            if (!rutaExiste)
            {
                return BadRequest($"La ruta con ID '{restriccionRuta.IdRuta}' no existe.");
            }

            if (restriccionRuta.FechaInicio.HasValue && restriccionRuta.FechaFin.HasValue && restriccionRuta.FechaFin.Value < restriccionRuta.FechaInicio.Value)
            {
                return BadRequest("La fecha de fin no puede ser anterior a la fecha de inicio.");
            }

            context.RestriccionRuta.Add(restriccionRuta);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRestriccionRuta", new { id = restriccionRuta.Id }, restriccionRuta);
        }

        // PUT: api/RestriccionRuta/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRestriccionRuta(long id, [FromBody] RestriccionRuta restriccionRuta)
        {
            if (id != restriccionRuta.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var restriccionToUpdate = await context.RestriccionRuta.FindAsync(id);
            if (restriccionToUpdate == null)
            {
                return NotFound("Restricción de ruta no encontrada.");
            }

            if (restriccionToUpdate.IdRuta != restriccionRuta.IdRuta)
            {
                var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == restriccionRuta.IdRuta);
                if (!rutaExiste)
                {
                    return BadRequest($"La ruta con ID '{restriccionRuta.IdRuta}' no existe.");
                }
            }

            if (restriccionRuta.FechaInicio.HasValue && restriccionRuta.FechaFin.HasValue && restriccionRuta.FechaFin.Value < restriccionRuta.FechaInicio.Value)
            {
                return BadRequest("La fecha de fin no puede ser anterior a la fecha de inicio.");
            }

            context.Entry(restriccionToUpdate).CurrentValues.SetValues(restriccionRuta);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.RestriccionRuta.AnyAsync(e => e.Id == id))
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
