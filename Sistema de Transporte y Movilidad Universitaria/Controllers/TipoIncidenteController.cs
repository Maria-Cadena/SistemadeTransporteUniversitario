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
    public class TipoIncidenteController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoIncidenteController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoIncidente
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoIncidente>>> GetTiposIncidente()
        {
            return Ok(await context.TipoIncidente.ToListAsync());
        }

        // GET: api/TipoIncidente/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoIncidente>> GetTipoIncidente(int id)
        {
            var tipoIncidente = await context.TipoIncidente.FindAsync(id);

            if (tipoIncidente == null)
            {
                return NotFound("Tipo de incidente no encontrado.");
            }

            return Ok(tipoIncidente);
        }

        // POST: api/TipoIncidente
        [HttpPost]
        public async Task<ActionResult<TipoIncidente>> PostTipoIncidente([FromBody] TipoIncidente tipoIncidente)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoIncidente.AnyAsync(ti => ti.Nombre.ToLower() == tipoIncidente.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un tipo de incidente con el mismo nombre.");
            }

            context.TipoIncidente.Add(tipoIncidente);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoIncidente", new { id = tipoIncidente.Id }, tipoIncidente);
        }

        // PUT: api/TipoIncidente/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoIncidente(int id, [FromBody] TipoIncidente tipoIncidente)
        {
            if (id != tipoIncidente.Id)
            {
                return BadRequest("El ID del tipo de incidente no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoIncidente.FindAsync(id);
            if (tipoToUpdate == null)
            {
                return NotFound("Tipo de incidente no encontrado.");
            }

            var nombreDuplicado = await context.TipoIncidente.AnyAsync(ti =>
                ti.Nombre.ToLower() == tipoIncidente.Nombre.ToLower() && ti.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro tipo de incidente con el mismo nombre.");
            }

            context.Entry(tipoToUpdate).CurrentValues.SetValues(tipoIncidente);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.TipoIncidente.AnyAsync(e => e.Id == id))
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
