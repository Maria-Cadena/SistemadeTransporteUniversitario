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
    public class CuentaContableController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CuentaContableController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/CuentaContable
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CuentaContable>>> GetCuentasContables()
        {
            return Ok(await context.CuentaContable.ToListAsync());
        }

        // GET: api/CuentaContable/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CuentaContable>> GetCuentaContable(int id)
        {
            var cuentaContable = await context.CuentaContable.FindAsync(id);

            if (cuentaContable == null)
            {
                return NotFound("Cuenta contable no encontrada.");
            }

            return Ok(cuentaContable);
        }

        // POST: api/CuentaContable
        [HttpPost]
        public async Task<ActionResult<CuentaContable>> PostCuentaContable([FromBody] CuentaContable cuentaContable)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.CuentaContable.AnyAsync(cc => cc.Nombre.ToLower() == cuentaContable.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe una cuenta contable con el mismo nombre.");
            }

            context.CuentaContable.Add(cuentaContable);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCuentaContable", new { id = cuentaContable.Id }, cuentaContable);
        }

        // PUT: api/CuentaContable/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCuentaContable(int id, [FromBody] CuentaContable cuentaContable)
        {
            if (id != cuentaContable.Id)
            {
                return BadRequest("El ID de la cuenta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cuentaToUpdate = await context.CuentaContable.FindAsync(id);
            if (cuentaToUpdate == null)
            {
                return NotFound("Cuenta contable no encontrada.");
            }

            var nombreDuplicado = await context.CuentaContable.AnyAsync(cc =>
                cc.Nombre.ToLower() == cuentaContable.Nombre.ToLower() && cc.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otra cuenta contable con el mismo nombre.");
            }

            context.Entry(cuentaToUpdate).CurrentValues.SetValues(cuentaContable);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.CuentaContable.AnyAsync(e => e.Id == id))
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
