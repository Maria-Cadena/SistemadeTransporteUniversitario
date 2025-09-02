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
    public class TipoMantenimientoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoMantenimientoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoMantenimiento
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoMantenimiento>>> GetTiposMantenimiento()
        {
            return Ok(await context.TipoMantenimiento.ToListAsync());
        }

        // GET: api/TipoMantenimiento/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoMantenimiento>> GetTipoMantenimiento(int id)
        {
            var tipoMantenimiento = await context.TipoMantenimiento.FindAsync(id);

            if (tipoMantenimiento == null)
            {
                return NotFound("Tipo de mantenimiento no encontrado.");
            }

            return Ok(tipoMantenimiento);
        }

        // POST: api/TipoMantenimiento
        [HttpPost]
        public async Task<ActionResult<TipoMantenimiento>> PostTipoMantenimiento([FromBody] TipoMantenimiento tipoMantenimiento)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoMantenimiento.AnyAsync(tm => tm.Nombre.ToLower() == tipoMantenimiento.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un tipo de mantenimiento con el mismo nombre.");
            }

            context.TipoMantenimiento.Add(tipoMantenimiento);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoMantenimiento", new { id = tipoMantenimiento.Id }, tipoMantenimiento);
        }

        // PUT: api/TipoMantenimiento/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoMantenimiento(int id, [FromBody] TipoMantenimiento tipoMantenimiento)
        {
            if (id != tipoMantenimiento.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoMantenimiento.FindAsync(id);
            if (tipoToUpdate == null)
            {
                return NotFound("Tipo de mantenimiento no encontrado.");
            }

            var nombreDuplicado = await context.TipoMantenimiento.AnyAsync(tm =>
                tm.Nombre.ToLower() == tipoMantenimiento.Nombre.ToLower() && tm.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro tipo de mantenimiento con el mismo nombre.");
            }

            context.Entry(tipoToUpdate).CurrentValues.SetValues(tipoMantenimiento);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.TipoMantenimiento.AnyAsync(e => e.Id == id))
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
