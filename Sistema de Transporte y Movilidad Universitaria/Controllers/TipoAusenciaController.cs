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
    public class TipoAusenciaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoAusenciaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoAusencia>>> GetTiposAusenciaActivos()
        {
            return Ok(await context.TipoAusencia.Where(ta => !ta.IsDeleted).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TipoAusencia>> GetTipoAusencia(int id)
        {
            var tipoAusencia = await context.TipoAusencia.FirstOrDefaultAsync(ta => ta.Id == id && !ta.IsDeleted);

            if (tipoAusencia == null)
            {
                return NotFound("El tipo de ausencia no se encontro o ha sido eliminado.");
            }

            return Ok(tipoAusencia);
        }

        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<TipoAusencia>> GetTipoAusenciaPorNombre(string nombre)
        {
            var tipoAusencia = await context.TipoAusencia.FirstOrDefaultAsync(ta => ta.Nombre.ToLower() == nombre.ToLower() && !ta.IsDeleted);

            if (tipoAusencia == null)
            {
                return NotFound($"No se encontro un tipo de ausencia activo con el nombre '{nombre}'.");
            }

            return Ok(tipoAusencia);
        }

        [HttpGet("admin/todos")]
        public async Task<ActionResult<IEnumerable<TipoAusencia>>> GetTodosLosTiposAusencia()
        {
            return Ok(await context.TipoAusencia.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<TipoAusencia>> PostTipoAusencia([FromBody] TipoAusencia tipoAusencia)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoAusencia.AnyAsync(ta => ta.Nombre.ToLower() == tipoAusencia.Nombre.ToLower() && !ta.IsDeleted);
            if (nombreExiste)
            {
                return Conflict($"Ya existe un tipo de ausencia con el nombre '{tipoAusencia.Nombre}'.");
            }

            context.TipoAusencia.Add(tipoAusencia);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoAusencia", new { id = tipoAusencia.Id }, tipoAusencia);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoAusencia(int id, [FromBody] TipoAusencia tipoAusencia)
        {
            if (id != tipoAusencia.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoAusenciaToUpdate = await context.TipoAusencia.FirstOrDefaultAsync(ta => ta.Id == id && !ta.IsDeleted);
            if (tipoAusenciaToUpdate == null)
            {
                return NotFound("El tipo de ausencia no se encontro o ya ha sido eliminado.");
            }

            var nombreDuplicado = await context.TipoAusencia.AnyAsync(ta => ta.Nombre.ToLower() == tipoAusencia.Nombre.ToLower() && ta.Id != id && !ta.IsDeleted);
            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otro tipo de ausencia activo con el nombre '{tipoAusencia.Nombre}'.");
            }

            tipoAusenciaToUpdate.Nombre = tipoAusencia.Nombre;
            context.Entry(tipoAusenciaToUpdate).State = EntityState.Modified;
            context.Entry(tipoAusenciaToUpdate).Property(ta => ta.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoAusenciaExists(id))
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
        public async Task<IActionResult> DeleteTipoAusencia(int id)
        {
            var tipoAusencia = await context.TipoAusencia.FirstOrDefaultAsync(ta => ta.Id == id && !ta.IsDeleted);
            if (tipoAusencia == null)
            {
                return NotFound("El tipo de ausencia no se encontro o ya ha sido eliminado.");
            }

            tipoAusencia.IsDeleted = true;
            context.Entry(tipoAusencia).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoAusenciaExists(int id)
        {
            return context.TipoAusencia.Any(e => e.Id == id && !e.IsDeleted);
        }
    }
}
