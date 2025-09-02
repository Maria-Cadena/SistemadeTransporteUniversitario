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
    public class DistanciaRutaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public DistanciaRutaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/DistanciaRuta
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DistanciaRuta>>> GetDistanciasRuta()
        {
            return Ok(await context.DistanciaRuta.ToListAsync());
        }

        // GET: api/DistanciaRuta/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DistanciaRuta>> GetDistanciaRuta(long id)
        {
            var distanciaRuta = await context.DistanciaRuta.FindAsync(id);

            if (distanciaRuta == null)
            {
                return NotFound("Distancia de ruta no encontrada.");
            }

            return Ok(distanciaRuta);
        }

        // POST: api/DistanciaRuta
        [HttpPost]
        public async Task<ActionResult<DistanciaRuta>> PostDistanciaRuta([FromBody] DistanciaRuta distanciaRuta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == distanciaRuta.IdRuta);
            if (!rutaExiste)
            {
                return BadRequest($"La ruta con ID '{distanciaRuta.IdRuta}' no existe.");
            }

            var distanciaExiste = await context.DistanciaRuta.AnyAsync(dr => dr.IdRuta == distanciaRuta.IdRuta);
            if (distanciaExiste)
            {
                return BadRequest("Ya existe una distancia registrada para esta ruta.");
            }

            context.DistanciaRuta.Add(distanciaRuta);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetDistanciaRuta", new { id = distanciaRuta.Id }, distanciaRuta);
        }

        // PUT: api/DistanciaRuta/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDistanciaRuta(long id, [FromBody] DistanciaRuta distanciaRuta)
        {
            if (id != distanciaRuta.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var distanciaToUpdate = await context.DistanciaRuta.FindAsync(id);
            if (distanciaToUpdate == null)
            {
                return NotFound("Distancia de ruta no encontrada.");
            }

            if (distanciaToUpdate.IdRuta != distanciaRuta.IdRuta)
            {
                var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == distanciaRuta.IdRuta);
                if (!rutaExiste)
                {
                    return BadRequest($"La ruta con ID '{distanciaRuta.IdRuta}' no existe.");
                }
            }

            var distanciaDuplicada = await context.DistanciaRuta.AnyAsync(dr =>
                dr.IdRuta == distanciaRuta.IdRuta &&
                dr.Id != id);

            if (distanciaDuplicada)
            {
                return BadRequest("Ya existe otra distancia registrada para esta ruta.");
            }

            context.Entry(distanciaToUpdate).CurrentValues.SetValues(distanciaRuta);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.DistanciaRuta.AnyAsync(e => e.Id == id))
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
