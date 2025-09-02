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
    public class RepuestoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RepuestoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Repuesto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Repuesto>>> GetRepuestos()
        {
            return Ok(await context.Repuesto.ToListAsync());
        }

        // GET: api/Repuesto/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Repuesto>> GetRepuesto(int id)
        {
            var repuesto = await context.Repuesto.FindAsync(id);

            if (repuesto == null)
            {
                return NotFound("Repuesto no encontrado.");
            }

            return Ok(repuesto);
        }

        // POST: api/Repuesto
        [HttpPost]
        public async Task<ActionResult<Repuesto>> PostRepuesto([FromBody] Repuesto repuesto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.Repuesto.AnyAsync(r => r.Nombre.ToLower() == repuesto.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un repuesto con el mismo nombre.");
            }

            context.Repuesto.Add(repuesto);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRepuesto", new { id = repuesto.Id }, repuesto);
        }

        // PUT: api/Repuesto/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRepuesto(int id, [FromBody] Repuesto repuesto)
        {
            if (id != repuesto.Id)
            {
                return BadRequest("El ID del repuesto no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var repuestoToUpdate = await context.Repuesto.FindAsync(id);
            if (repuestoToUpdate == null)
            {
                return NotFound("Repuesto no encontrado.");
            }

            var nombreDuplicado = await context.Repuesto.AnyAsync(r =>
                r.Nombre.ToLower() == repuesto.Nombre.ToLower() && r.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro repuesto con el mismo nombre.");
            }

            context.Entry(repuestoToUpdate).CurrentValues.SetValues(repuesto);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Repuesto.AnyAsync(e => e.Id == id))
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
