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
    public class TipoCombustibleController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoCombustibleController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoCombustible
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoCombustible>>> GetTiposCombustible()
        {
            return Ok(await context.TipoCombustible.ToListAsync());
        }

        // GET: api/TipoCombustible/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoCombustible>> GetTipoCombustible(int id)
        {
            var tipoCombustible = await context.TipoCombustible.FindAsync(id);

            if (tipoCombustible == null)
            {
                return NotFound("Tipo de combustible no encontrado.");
            }

            return Ok(tipoCombustible);
        }

        // POST: api/TipoCombustible
        [HttpPost]
        public async Task<ActionResult<TipoCombustible>> PostTipoCombustible([FromBody] TipoCombustible tipoCombustible)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoCombustible.AnyAsync(tc => tc.Nombre.ToLower() == tipoCombustible.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un tipo de combustible con el mismo nombre.");
            }

            context.TipoCombustible.Add(tipoCombustible);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoCombustible", new { id = tipoCombustible.Id }, tipoCombustible);
        }

        // PUT: api/TipoCombustible/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoCombustible(int id, [FromBody] TipoCombustible tipoCombustible)
        {
            if (id != tipoCombustible.Id)
            {
                return BadRequest("El ID del tipo de combustible no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoCombustible.FindAsync(id);
            if (tipoToUpdate == null)
            {
                return NotFound("Tipo de combustible no encontrado.");
            }

            var nombreDuplicado = await context.TipoCombustible.AnyAsync(tc =>
                tc.Nombre.ToLower() == tipoCombustible.Nombre.ToLower() && tc.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro tipo de combustible con el mismo nombre.");
            }

            context.Entry(tipoToUpdate).CurrentValues.SetValues(tipoCombustible);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.TipoCombustible.AnyAsync(e => e.Id == id))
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
