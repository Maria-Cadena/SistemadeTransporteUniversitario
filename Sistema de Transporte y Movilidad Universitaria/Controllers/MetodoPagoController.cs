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
    public class MetodoPagoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        // GET: api/MetodoPago
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MetodoPago>>> GetMetodosPago()
        {
            return Ok(await context.MetodoPago.ToListAsync());
        }

        // GET: api/MetodoPago/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("{id}")]
        public async Task<ActionResult<MetodoPago>> GetMetodoPago(Guid id)
        {
            var metodoPago = await context.MetodoPago.FindAsync(id);

            if (metodoPago == null)
            {
                return NotFound("Método de pago no encontrado.");
            }

            return Ok(metodoPago);
        }

        // POST: api/MetodoPago
        [HttpPost]
        public async Task<ActionResult<MetodoPago>> PostMetodoPago([FromBody] MetodoPago metodoPago)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.MetodoPago.AnyAsync(mp => mp.NombreMetodo.ToLower() == metodoPago.NombreMetodo.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un método de pago con el mismo nombre.");
            }

            metodoPago.Id = Guid.NewGuid();

            context.MetodoPago.Add(metodoPago);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetMetodoPago", new { id = metodoPago.Id }, metodoPago);
        }

        // PUT: api/MetodoPago/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMetodoPago(Guid id, [FromBody] MetodoPago metodoPago)
        {
            if (id != metodoPago.Id)
            {
                return BadRequest("El ID del método de pago no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var metodoToUpdate = await context.MetodoPago.FindAsync(id);
            if (metodoToUpdate == null)
            {
                return NotFound("Método de pago no encontrado.");
            }

            var nombreDuplicado = await context.MetodoPago.AnyAsync(mp =>
                mp.NombreMetodo.ToLower() == metodoPago.NombreMetodo.ToLower() && mp.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro método de pago con el mismo nombre.");
            }

            context.Entry(metodoToUpdate).CurrentValues.SetValues(metodoPago);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.MetodoPago.AnyAsync(e => e.Id == id))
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
