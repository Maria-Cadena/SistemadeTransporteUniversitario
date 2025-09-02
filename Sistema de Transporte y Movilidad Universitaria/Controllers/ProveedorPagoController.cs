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
    public class ProveedorPagoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ProveedorPagoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/ProveedorPago
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProveedorPago>>> GetProveedoresPago()
        {
            return Ok(await context.ProveedorPago.ToListAsync());
        }

        // GET: api/ProveedorPago/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProveedorPago>> GetProveedorPago(int id)
        {
            var proveedorPago = await context.ProveedorPago.FindAsync(id);

            if (proveedorPago == null)
            {
                return NotFound("Proveedor de pago no encontrado.");
            }

            return Ok(proveedorPago);
        }

        // POST: api/ProveedorPago
        [HttpPost]
        public async Task<ActionResult<ProveedorPago>> PostProveedorPago([FromBody] ProveedorPago proveedorPago)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.ProveedorPago.AnyAsync(pp => pp.NombreProveedor.ToLower() == proveedorPago.NombreProveedor.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un proveedor de pago con el mismo nombre.");
            }

            context.ProveedorPago.Add(proveedorPago);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetProveedorPago", new { id = proveedorPago.Id }, proveedorPago);
        }

        // PUT: api/ProveedorPago/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProveedorPago(int id, [FromBody] ProveedorPago proveedorPago)
        {
            if (id != proveedorPago.Id)
            {
                return BadRequest("El ID del proveedor no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var proveedorToUpdate = await context.ProveedorPago.FindAsync(id);
            if (proveedorToUpdate == null)
            {
                return NotFound("Proveedor de pago no encontrado.");
            }

            var nombreDuplicado = await context.ProveedorPago.AnyAsync(pp =>
                pp.NombreProveedor.ToLower() == proveedorPago.NombreProveedor.ToLower() && pp.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro proveedor de pago con el mismo nombre.");
            }

            context.Entry(proveedorToUpdate).CurrentValues.SetValues(proveedorPago);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.ProveedorPago.AnyAsync(e => e.Id == id))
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
