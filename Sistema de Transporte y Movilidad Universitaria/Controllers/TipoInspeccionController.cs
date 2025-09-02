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
    public class TipoInspeccionController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoInspeccionController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoInspeccion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoInspeccion>>> GetTiposInspeccion()
        {
            return Ok(await context.TipoInspeccion.ToListAsync());
        }

        // GET: api/TipoInspeccion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoInspeccion>> GetTipoInspeccion(int id)
        {
            var tipoInspeccion = await context.TipoInspeccion.FindAsync(id);

            if (tipoInspeccion == null)
            {
                return NotFound("Tipo de inspección no encontrado.");
            }

            return Ok(tipoInspeccion);
        }

        // POST: api/TipoInspeccion
        [HttpPost]
        public async Task<ActionResult<TipoInspeccion>> PostTipoInspeccion([FromBody] TipoInspeccion tipoInspeccion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoInspeccion.AnyAsync(ti => ti.Nombre.ToLower() == tipoInspeccion.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un tipo de inspección con el mismo nombre.");
            }

            context.TipoInspeccion.Add(tipoInspeccion);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoInspeccion", new { id = tipoInspeccion.Id }, tipoInspeccion);
        }

        // PUT: api/TipoInspeccion/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoInspeccion(int id, [FromBody] TipoInspeccion tipoInspeccion)
        {
            if (id != tipoInspeccion.Id)
            {
                return BadRequest("El ID del tipo de inspección no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoInspeccion.FindAsync(id);
            if (tipoToUpdate == null)
            {
                return NotFound("Tipo de inspección no encontrado.");
            }

            var nombreDuplicado = await context.TipoInspeccion.AnyAsync(ti =>
                ti.Nombre.ToLower() == tipoInspeccion.Nombre.ToLower() && ti.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro tipo de inspección con el mismo nombre.");
            }

            context.Entry(tipoToUpdate).CurrentValues.SetValues(tipoInspeccion);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.TipoInspeccion.AnyAsync(e => e.Id == id))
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
