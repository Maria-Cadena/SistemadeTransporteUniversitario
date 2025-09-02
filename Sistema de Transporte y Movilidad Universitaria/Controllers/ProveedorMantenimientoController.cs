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
    public class ProveedorMantenimientoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ProveedorMantenimientoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/ProveedorMantenimiento
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProveedorMantenimiento>>> GetProveedoresMantenimiento()
        {
            return Ok(await context.ProveedorMantenimiento.ToListAsync());
        }

        // GET: api/ProveedorMantenimiento/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProveedorMantenimiento>> GetProveedorMantenimiento(int id)
        {
            var proveedorMantenimiento = await context.ProveedorMantenimiento.FindAsync(id);

            if (proveedorMantenimiento == null)
            {
                return NotFound("Proveedor de mantenimiento no encontrado.");
            }

            return Ok(proveedorMantenimiento);
        }

        // POST: api/ProveedorMantenimiento
        [HttpPost]
        public async Task<ActionResult<ProveedorMantenimiento>> PostProveedorMantenimiento([FromBody] ProveedorMantenimiento proveedorMantenimiento)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.ProveedorMantenimiento.AnyAsync(pm => pm.Nombre.ToLower() == proveedorMantenimiento.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un proveedor de mantenimiento con el mismo nombre.");
            }

            context.ProveedorMantenimiento.Add(proveedorMantenimiento);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetProveedorMantenimiento", new { id = proveedorMantenimiento.Id }, proveedorMantenimiento);
        }

        // PUT: api/ProveedorMantenimiento/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProveedorMantenimiento(int id, [FromBody] ProveedorMantenimiento proveedorMantenimiento)
        {
            if (id != proveedorMantenimiento.Id)
            {
                return BadRequest("El ID del proveedor no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var proveedorToUpdate = await context.ProveedorMantenimiento.FindAsync(id);
            if (proveedorToUpdate == null)
            {
                return NotFound("Proveedor de mantenimiento no encontrado.");
            }

            var nombreDuplicado = await context.ProveedorMantenimiento.AnyAsync(pm =>
                pm.Nombre.ToLower() == proveedorMantenimiento.Nombre.ToLower() && pm.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro proveedor de mantenimiento con el mismo nombre.");
            }

            context.Entry(proveedorToUpdate).CurrentValues.SetValues(proveedorMantenimiento);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.ProveedorMantenimiento.AnyAsync(e => e.Id == id))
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
