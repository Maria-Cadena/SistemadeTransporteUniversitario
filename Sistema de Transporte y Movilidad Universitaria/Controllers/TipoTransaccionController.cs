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
    public class TipoTransaccionController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoTransaccionController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoTransaccion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoTransaccion>>> GetTiposTransaccion()
        {
            return Ok(await context.TipoTransaccion.ToListAsync());
        }

        // GET: api/TipoTransaccion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoTransaccion>> GetTipoTransaccion(int id)
        {
            var tipoTransaccion = await context.TipoTransaccion.FindAsync(id);

            if (tipoTransaccion == null)
            {
                return NotFound("Tipo de transacción no encontrado.");
            }

            return Ok(tipoTransaccion);
        }

        // POST: api/TipoTransaccion
        [HttpPost]
        public async Task<ActionResult<TipoTransaccion>> PostTipoTransaccion([FromBody] TipoTransaccion tipoTransaccion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoTransaccion.AnyAsync(tt => tt.Nombre.ToLower() == tipoTransaccion.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un tipo de transacción con el mismo nombre.");
            }

            context.TipoTransaccion.Add(tipoTransaccion);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoTransaccion", new { id = tipoTransaccion.Id }, tipoTransaccion);
        }

        // PUT: api/TipoTransaccion/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoTransaccion(int id, [FromBody] TipoTransaccion tipoTransaccion)
        {
            if (id != tipoTransaccion.Id)
            {
                return BadRequest("El ID del tipo de transacción no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoTransaccion.FindAsync(id);
            if (tipoToUpdate == null)
            {
                return NotFound("Tipo de transacción no encontrado.");
            }

            var nombreDuplicado = await context.TipoTransaccion.AnyAsync(tt =>
                tt.Nombre.ToLower() == tipoTransaccion.Nombre.ToLower() && tt.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro tipo de transacción con el mismo nombre.");
            }

            context.Entry(tipoToUpdate).CurrentValues.SetValues(tipoTransaccion);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.TipoTransaccion.AnyAsync(e => e.Id == id))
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
