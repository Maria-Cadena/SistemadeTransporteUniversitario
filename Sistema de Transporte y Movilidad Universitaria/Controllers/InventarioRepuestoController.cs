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
    public class InventarioRepuestoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public InventarioRepuestoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/InventarioRepuesto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventarioRepuesto>>> GetInventariosRepuesto()
        {
            return Ok(await context.InventarioRepuesto.ToListAsync());
        }

        // GET: api/InventarioRepuesto/5
        [HttpGet("{id}")]
        public async Task<ActionResult<InventarioRepuesto>> GetInventarioRepuesto(int id)
        {
            var inventarioRepuesto = await context.InventarioRepuesto.FindAsync(id);

            if (inventarioRepuesto == null)
            {
                return NotFound("Inventario de repuesto no encontrado.");
            }

            return Ok(inventarioRepuesto);
        }

        // POST: api/InventarioRepuesto
        [HttpPost]
        public async Task<ActionResult<InventarioRepuesto>> PostInventarioRepuesto([FromBody] InventarioRepuesto inventarioRepuesto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var repuestoExiste = await context.Repuesto.AnyAsync(r => r.Id == inventarioRepuesto.IdRepuesto);
            if (!repuestoExiste)
            {
                return BadRequest($"El repuesto con ID '{inventarioRepuesto.IdRepuesto}' no existe.");
            }

            var inventarioExiste = await context.InventarioRepuesto.AnyAsync(ir => ir.IdRepuesto == inventarioRepuesto.IdRepuesto);
            if (inventarioExiste)
            {

                return BadRequest("Ya existe una entrada de inventario para este repuesto.");
            }

            context.InventarioRepuesto.Add(inventarioRepuesto);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetInventarioRepuesto", new { id = inventarioRepuesto.Id }, inventarioRepuesto);
        }

        // PUT: api/InventarioRepuesto/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInventarioRepuesto(int id, [FromBody] InventarioRepuesto inventarioRepuesto)
        {
            if (id != inventarioRepuesto.Id)
            {
                return BadRequest("El ID del inventario no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var inventarioToUpdate = await context.InventarioRepuesto.FindAsync(id);
            if (inventarioToUpdate == null)
            {
                return NotFound("Inventario de repuesto no encontrado.");
            }

            if (inventarioToUpdate.IdRepuesto != inventarioRepuesto.IdRepuesto)
            {
                var repuestoExiste = await context.Repuesto.AnyAsync(r => r.Id == inventarioRepuesto.IdRepuesto);
                if (!repuestoExiste)
                {
                    return BadRequest($"El repuesto con ID '{inventarioRepuesto.IdRepuesto}' no existe.");
                }

                var inventarioDuplicado = await context.InventarioRepuesto.AnyAsync(ir =>
                    ir.IdRepuesto == inventarioRepuesto.IdRepuesto && ir.Id != id);

                if (inventarioDuplicado)
                {
                    return BadRequest("Ya existe una entrada de inventario para este repuesto.");
                }
            }

            context.Entry(inventarioToUpdate).CurrentValues.SetValues(inventarioRepuesto);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.InventarioRepuesto.AnyAsync(e => e.Id == id))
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
