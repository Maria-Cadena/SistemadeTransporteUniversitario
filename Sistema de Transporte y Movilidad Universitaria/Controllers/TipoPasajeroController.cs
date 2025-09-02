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
    public class TipoPasajeroController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoPasajeroController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoPasajero
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoPasajero>>> GetTiposPasajero()
        {
            return Ok(await context.TipoPasajero.ToListAsync());
        }

        // GET: api/TipoPasajero/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoPasajero>> GetTipoPasajero(int id)
        {
            var tipoPasajero = await context.TipoPasajero.FindAsync(id);

            if (tipoPasajero == null)
            {
                return NotFound("Tipo de pasajero no encontrado.");
            }

            return Ok(tipoPasajero);
        }

        // POST: api/TipoPasajero
        [HttpPost]
        public async Task<ActionResult<TipoPasajero>> PostTipoPasajero([FromBody] TipoPasajero tipoPasajero)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoPasajero.AnyAsync(tp => tp.Nombre.ToLower() == tipoPasajero.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un tipo de pasajero con el mismo nombre.");
            }

            context.TipoPasajero.Add(tipoPasajero);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoPasajero", new { id = tipoPasajero.Id }, tipoPasajero);
        }

        // PUT: api/TipoPasajero/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoPasajero(int id, [FromBody] TipoPasajero tipoPasajero)
        {
            if (id != tipoPasajero.Id)
            {
                return BadRequest("El ID del tipo de pasajero no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoPasajero.FindAsync(id);
            if (tipoToUpdate == null)
            {
                return NotFound("Tipo de pasajero no encontrado.");
            }

            var nombreDuplicado = await context.TipoPasajero.AnyAsync(tp =>
                tp.Nombre.ToLower() == tipoPasajero.Nombre.ToLower() && tp.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro tipo de pasajero con el mismo nombre.");
            }

            context.Entry(tipoToUpdate).CurrentValues.SetValues(tipoPasajero);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.TipoPasajero.AnyAsync(e => e.Id == id))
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
