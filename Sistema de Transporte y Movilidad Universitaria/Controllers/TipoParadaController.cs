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
    public class TipoParadaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoParadaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoParada
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoParada>>> GetTiposParada()
        {
            return Ok(await context.TipoParada.ToListAsync());
        }

        // GET: api/TipoParada/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoParada>> GetTipoParada(int id)
        {
            var tipoParada = await context.TipoParada.FindAsync(id);

            if (tipoParada == null)
            {
                return NotFound("Tipo de parada no encontrado.");
            }

            return Ok(tipoParada);
        }

        // POST: api/TipoParada
        [HttpPost]
        public async Task<ActionResult<TipoParada>> PostTipoParada([FromBody] TipoParada tipoParada)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoParada.AnyAsync(tp => tp.Nombre.ToLower() == tipoParada.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un tipo de parada con el mismo nombre.");
            }

            context.TipoParada.Add(tipoParada);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoParada", new { id = tipoParada.Id }, tipoParada);
        }

        // PUT: api/TipoParada/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoParada(int id, [FromBody] TipoParada tipoParada)
        {
            if (id != tipoParada.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoParadaToUpdate = await context.TipoParada.FindAsync(id);
            if (tipoParadaToUpdate == null)
            {
                return NotFound("Tipo de parada no encontrado.");
            }

            var nombreDuplicado = await context.TipoParada.AnyAsync(tp =>
                tp.Nombre.ToLower() == tipoParada.Nombre.ToLower() && tp.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro tipo de parada con el mismo nombre.");
            }

            context.Entry(tipoParadaToUpdate).CurrentValues.SetValues(tipoParada);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.TipoParada.AnyAsync(e => e.Id == id))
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
