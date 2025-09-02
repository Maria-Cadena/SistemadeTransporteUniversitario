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
    public class TipoEncuestaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoEncuestaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoEncuesta>>> GetTiposEncuestaActivos()
        {
            return Ok(await context.TipoEncuesta.Where(te => !te.IsDeleted).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TipoEncuesta>> GetTipoEncuesta(int id)
        {
            var tipoEncuesta = await context.TipoEncuesta.FirstOrDefaultAsync(te => te.Id == id && !te.IsDeleted);

            if (tipoEncuesta == null)
            {
                return NotFound("El tipo de encuesta no se encontro o ha sido eliminado.");
            }

            return Ok(tipoEncuesta);
        }

        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<TipoEncuesta>> GetTipoEncuestaPorNombre(string nombre)
        {
            var tipoEncuesta = await context.TipoEncuesta.FirstOrDefaultAsync(te => te.Nombre.ToLower() == nombre.ToLower() && !te.IsDeleted);

            if (tipoEncuesta == null)
            {
                return NotFound($"No se encontro un tipo de encuesta activo con el nombre '{nombre}'.");
            }

            return Ok(tipoEncuesta);
        }

        [HttpGet("admin/todos")]
        public async Task<ActionResult<IEnumerable<TipoEncuesta>>> GetTodosLosTiposEncuesta()
        {
            return Ok(await context.TipoEncuesta.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<TipoEncuesta>> PostTipoEncuesta([FromBody] TipoEncuesta tipoEncuesta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoEncuesta.AnyAsync(te => te.Nombre.ToLower() == tipoEncuesta.Nombre.ToLower() && !te.IsDeleted);
            if (nombreExiste)
            {
                return Conflict($"Ya existe un tipo de encuesta con el nombre '{tipoEncuesta.Nombre}'.");
            }

            context.TipoEncuesta.Add(tipoEncuesta);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoEncuesta", new { id = tipoEncuesta.Id }, tipoEncuesta);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoEncuesta(int id, [FromBody] TipoEncuesta tipoEncuesta)
        {
            if (id != tipoEncuesta.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoEncuestaToUpdate = await context.TipoEncuesta.FirstOrDefaultAsync(te => te.Id == id && !te.IsDeleted);
            if (tipoEncuestaToUpdate == null)
            {
                return NotFound("El tipo de encuesta no se encontro o ya ha sido eliminado.");
            }

            var nombreDuplicado = await context.TipoEncuesta.AnyAsync(te => te.Nombre.ToLower() == tipoEncuesta.Nombre.ToLower() && te.Id != id && !te.IsDeleted);
            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otro tipo de encuesta activo con el nombre '{tipoEncuesta.Nombre}'.");
            }

            tipoEncuestaToUpdate.Nombre = tipoEncuesta.Nombre;
            context.Entry(tipoEncuestaToUpdate).State = EntityState.Modified;
            context.Entry(tipoEncuestaToUpdate).Property(te => te.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoEncuestaExists(id))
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoEncuesta(int id)
        {
            var tipoEncuesta = await context.TipoEncuesta.FirstOrDefaultAsync(te => te.Id == id && !te.IsDeleted);
            if (tipoEncuesta == null)
            {
                return NotFound("El tipo de encuesta no se encontro o ya ha sido eliminado.");
            }

            tipoEncuesta.IsDeleted = true;
            context.Entry(tipoEncuesta).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoEncuestaExists(int id)
        {
            return context.TipoEncuesta.Any(e => e.Id == id && !e.IsDeleted);
        }
    }
}
