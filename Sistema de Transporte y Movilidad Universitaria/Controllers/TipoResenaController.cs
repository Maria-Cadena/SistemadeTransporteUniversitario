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
    public class TipoResenaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoResenaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoResena
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoResena>>> GetTiposResena()
        {
            return Ok(await context.TipoResena.Where(tr => !tr.IsDeleted).ToListAsync());
        }

        // GET: api/TipoResena/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoResena>> GetTipoResena(int id)
        {
            var tipoResena = await context.TipoResena.FirstOrDefaultAsync(tr => tr.Id == id && !tr.IsDeleted);

            if (tipoResena == null)
            {
                return NotFound("No se encontro el tipo de reseña o ya ha sido eliminado.");
            }

            return Ok(tipoResena);
        }

        // GET: api/TipoResena/nombre/Positivo
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<TipoResena>> GetTipoResenaPorNombre(string nombre)
        {
            var tipoResena = await context.TipoResena
                                           .FirstOrDefaultAsync(tr => tr.Nombre.ToLower() == nombre.ToLower() && !tr.IsDeleted);

            if (tipoResena == null)
            {
                return NotFound($"No se encontro un tipo de reseña con el nombre '{nombre}'.");
            }

            return Ok(tipoResena);
        }

        // POST: api/TipoResena
        [HttpPost]
        public async Task<ActionResult<TipoResena>> PostTipoResena([FromBody] TipoResena tipoResena)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validacion de unicidad por nombre, ignorando mayusculas/minusculas.
            var nombreExiste = await context.TipoResena.AnyAsync(tr =>
                tr.Nombre.ToLower() == tipoResena.Nombre.ToLower() && !tr.IsDeleted);

            if (nombreExiste)
            {
                return Conflict($"Ya existe un tipo de reseña con el nombre '{tipoResena.Nombre}'.");
            }

            context.TipoResena.Add(tipoResena);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoResena", new { id = tipoResena.Id }, tipoResena);
        }

        // PUT: api/TipoResena/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoResena(int id, [FromBody] TipoResena tipoResena)
        {
            if (id != tipoResena.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoResena.FirstOrDefaultAsync(tr => tr.Id == id && !tr.IsDeleted);
            if (tipoToUpdate == null)
            {
                return NotFound("No se encontro el tipo de reseña para actualizar o ya ha sido eliminado.");
            }

            // Validacion de unicidad para la actualizacion, excluyendo el registro actual.
            var nombreDuplicado = await context.TipoResena.AnyAsync(tr =>
                tr.Nombre.ToLower() == tipoResena.Nombre.ToLower() &&
                tr.Id != id &&
                !tr.IsDeleted);

            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otro tipo de reseña con el nombre '{tipoResena.Nombre}'.");
            }

            tipoToUpdate.Nombre = tipoResena.Nombre;
            context.Entry(tipoToUpdate).State = EntityState.Modified;
            context.Entry(tipoToUpdate).Property(tr => tr.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoResenaExists(id))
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

        // DELETE: api/TipoResena/5 
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoResena(int id)
        {
            var tipoResena = await context.TipoResena.FirstOrDefaultAsync(tr => tr.Id == id && !tr.IsDeleted);
            if (tipoResena == null)
            {
                return NotFound("No se encontro el tipo de reseña o ya ha sido eliminado.");
            }

            tipoResena.IsDeleted = true;
            context.Entry(tipoResena).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoResenaExists(int id)
        {
            return context.TipoResena.Any(e => e.Id == id && !e.IsDeleted);
        }
    }
}
