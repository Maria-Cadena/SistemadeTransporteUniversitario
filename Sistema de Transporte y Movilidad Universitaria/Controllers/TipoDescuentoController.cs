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
    public class TipoDescuentoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoDescuentoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoDescuento
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoDescuento>>> GetTiposDescuento()
        {
            return Ok(await context.TipoDescuento.ToListAsync());
        }

        // GET: api/TipoDescuento/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoDescuento>> GetTipoDescuento(int id)
        {
            var tipoDescuento = await context.TipoDescuento.FindAsync(id);

            if (tipoDescuento == null)
            {
                return NotFound("Tipo de descuento no encontrado.");
            }

            return Ok(tipoDescuento);
        }

        // POST: api/TipoDescuento
        [HttpPost]
        public async Task<ActionResult<TipoDescuento>> PostTipoDescuento([FromBody] TipoDescuento tipoDescuento)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoDescuento.AnyAsync(td => td.Nombre.ToLower() == tipoDescuento.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un tipo de descuento con el mismo nombre.");
            }

            context.TipoDescuento.Add(tipoDescuento);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoDescuento", new { id = tipoDescuento.Id }, tipoDescuento);
        }

        // PUT: api/TipoDescuento/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoDescuento(int id, [FromBody] TipoDescuento tipoDescuento)
        {
            if (id != tipoDescuento.Id)
            {
                return BadRequest("El ID del tipo de descuento no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoDescuento.FindAsync(id);
            if (tipoToUpdate == null)
            {
                return NotFound("Tipo de descuento no encontrado.");
            }

            var nombreDuplicado = await context.TipoDescuento.AnyAsync(td =>
                td.Nombre.ToLower() == tipoDescuento.Nombre.ToLower() && td.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro tipo de descuento con el mismo nombre.");
            }

            context.Entry(tipoToUpdate).CurrentValues.SetValues(tipoDescuento);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.TipoDescuento.AnyAsync(e => e.Id == id))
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
