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
    public class RutaCategoriaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RutaCategoriaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/RutaCategoria
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RutaCategoria>>> GetRutasCategorias()
        {
            return Ok(await context.RutaCategoria.ToListAsync());
        }

        // GET: api/RutaCategoria/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RutaCategoria>> GetRutaCategoria(int id)
        {
            var rutaCategoria = await context.RutaCategoria.FindAsync(id);

            if (rutaCategoria == null)
            {
                return NotFound("Asignación de ruta a categoría no encontrada.");
            }

            return Ok(rutaCategoria);
        }

        // POST: api/RutaCategoria
        [HttpPost]
        public async Task<ActionResult<RutaCategoria>> PostRutaCategoria([FromBody] RutaCategoria rutaCategoria)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == rutaCategoria.IdRuta);
            if (!rutaExiste)
            {
                return BadRequest($"La ruta con ID '{rutaCategoria.IdRuta}' no existe.");
            }

            var categoriaExiste = await context.CategoriaRuta.AnyAsync(c => c.Id == rutaCategoria.IdCategoria);
            if (!categoriaExiste)
            {
                return BadRequest($"La categoría con ID '{rutaCategoria.IdCategoria}' no existe.");
            }

            var asignacionExiste = await context.RutaCategoria.AnyAsync(rc =>
                rc.IdRuta == rutaCategoria.IdRuta && rc.IdCategoria == rutaCategoria.IdCategoria);
            if (asignacionExiste)
            {
                return BadRequest("Esta ruta ya está asignada a esta categoría.");
            }

            context.RutaCategoria.Add(rutaCategoria);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRutaCategoria", new { id = rutaCategoria.Id }, rutaCategoria);
        }

        // PUT: api/RutaCategoria/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRutaCategoria(int id, [FromBody] RutaCategoria rutaCategoria)
        {
            if (id != rutaCategoria.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var asignacionToUpdate = await context.RutaCategoria.FindAsync(id);
            if (asignacionToUpdate == null)
            {
                return NotFound("Asignación de ruta a categoría no encontrada.");
            }

            if (asignacionToUpdate.IdRuta != rutaCategoria.IdRuta)
            {
                var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == rutaCategoria.IdRuta);
                if (!rutaExiste)
                {
                    return BadRequest($"La ruta con ID '{rutaCategoria.IdRuta}' no existe.");
                }
            }

            if (asignacionToUpdate.IdCategoria != rutaCategoria.IdCategoria)
            {
                var categoriaExiste = await context.CategoriaRuta.AnyAsync(c => c.Id == rutaCategoria.IdCategoria);
                if (!categoriaExiste)
                {
                    return BadRequest($"La categoría con ID '{rutaCategoria.IdCategoria}' no existe.");
                }
            }

            var asignacionDuplicada = await context.RutaCategoria.AnyAsync(rc =>
                rc.IdRuta == rutaCategoria.IdRuta &&
                rc.IdCategoria == rutaCategoria.IdCategoria &&
                rc.Id != id);

            if (asignacionDuplicada)
            {
                return BadRequest("Esta ruta ya está asignada a esta categoría.");
            }

            context.Entry(asignacionToUpdate).CurrentValues.SetValues(rutaCategoria);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.RutaCategoria.AnyAsync(e => e.Id == id))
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
