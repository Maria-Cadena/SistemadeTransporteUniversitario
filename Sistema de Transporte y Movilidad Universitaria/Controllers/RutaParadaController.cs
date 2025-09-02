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
    public class RutaParadaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RutaParadaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/RutaParada
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RutaParada>>> GetRutasParadas()
        {
            return Ok(await context.RutaParada.ToListAsync());
        }

        // GET: api/RutaParada/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RutaParada>> GetRutaParada(int id)
        {
            var rutaParada = await context.RutaParada.FindAsync(id);

            if (rutaParada == null)
            {
                return NotFound("Asignación de ruta a parada no encontrada.");
            }

            return Ok(rutaParada);
        }

        // POST: api/RutaParada
        [HttpPost]
        public async Task<ActionResult<RutaParada>> PostRutaParada([FromBody] RutaParada rutaParada)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == rutaParada.IdRuta);
            if (!rutaExiste)
            {
                return BadRequest($"La ruta con ID '{rutaParada.IdRuta}' no existe.");
            }

            var paradaExiste = await context.Parada.AnyAsync(p => p.Id == rutaParada.IdParada);
            if (!paradaExiste)
            {
                return BadRequest($"La parada con ID '{rutaParada.IdParada}' no existe.");
            }

            var asignacionExiste = await context.RutaParada.AnyAsync(rp =>
                rp.IdRuta == rutaParada.IdRuta && rp.IdParada == rutaParada.IdParada);
            if (asignacionExiste)
            {
                return BadRequest("Esta parada ya está asignada a esta ruta.");
            }

            var ordenExiste = await context.RutaParada.AnyAsync(rp =>
                rp.IdRuta == rutaParada.IdRuta && rp.Orden == rutaParada.Orden);
            if (ordenExiste)
            {
                return BadRequest("Ya existe una parada con el mismo orden en esta ruta.");
            }

            context.RutaParada.Add(rutaParada);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRutaParada", new { id = rutaParada.Id }, rutaParada);
        }

        // PUT: api/RutaParada/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRutaParada(int id, [FromBody] RutaParada rutaParada)
        {
            if (id != rutaParada.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var asignacionToUpdate = await context.RutaParada.FindAsync(id);
            if (asignacionToUpdate == null)
            {
                return NotFound("Asignación de ruta a parada no encontrada.");
            }

            if (asignacionToUpdate.IdRuta != rutaParada.IdRuta)
            {
                var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == rutaParada.IdRuta);
                if (!rutaExiste)
                {
                    return BadRequest($"La ruta con ID '{rutaParada.IdRuta}' no existe.");
                }
            }

            if (asignacionToUpdate.IdParada != rutaParada.IdParada)
            {
                var paradaExiste = await context.Parada.AnyAsync(p => p.Id == rutaParada.IdParada);
                if (!paradaExiste)
                {
                    return BadRequest($"La parada con ID '{rutaParada.IdParada}' no existe.");
                }
            }

            var asignacionDuplicada = await context.RutaParada.AnyAsync(rp =>
                rp.IdRuta == rutaParada.IdRuta &&
                rp.IdParada == rutaParada.IdParada &&
                rp.Id != id);

            if (asignacionDuplicada)
            {
                return BadRequest("Esta parada ya está asignada a esta ruta.");
            }

            var ordenDuplicado = await context.RutaParada.AnyAsync(rp =>
                rp.IdRuta == rutaParada.IdRuta &&
                rp.Orden == rutaParada.Orden &&
                rp.Id != id);

            if (ordenDuplicado)
            {
                return BadRequest("Ya existe una parada con el mismo orden en esta ruta.");
            }

            context.Entry(asignacionToUpdate).CurrentValues.SetValues(rutaParada);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.RutaParada.AnyAsync(e => e.Id == id))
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
