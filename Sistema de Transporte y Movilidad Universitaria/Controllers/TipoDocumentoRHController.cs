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
    public class TipoDocumentoRHController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoDocumentoRHController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoDocumentoRH>>> GetTiposDocumentoRHActivos()
        {
            return Ok(await context.TipoDocumentoRH.Where(td => !td.IsDeleted).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TipoDocumentoRH>> GetTipoDocumentoRH(int id)
        {
            var tipoDocumento = await context.TipoDocumentoRH.FirstOrDefaultAsync(td => td.IdTipoDocumentoRh == id && !td.IsDeleted);

            if (tipoDocumento == null)
            {
                return NotFound("El tipo de documento no se encontro o ha sido eliminado.");
            }

            return Ok(tipoDocumento);
        }

        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<TipoDocumentoRH>> GetTipoDocumentoRHPorNombre(string nombre)
        {
            var tipoDocumento = await context.TipoDocumentoRH.FirstOrDefaultAsync(td => td.Nombre.ToLower() == nombre.ToLower() && !td.IsDeleted);

            if (tipoDocumento == null)
            {
                return NotFound($"No se encontro un tipo de documento activo con el nombre '{nombre}'.");
            }

            return Ok(tipoDocumento);
        }

        [HttpGet("admin/todos")]
        public async Task<ActionResult<IEnumerable<TipoDocumentoRH>>> GetTodosLosTiposDocumentoRH()
        {
            return Ok(await context.TipoDocumentoRH.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<TipoDocumentoRH>> PostTipoDocumentoRH([FromBody] TipoDocumentoRH tipoDocumentoRH)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoDocumentoRH.AnyAsync(td => td.Nombre.ToLower() == tipoDocumentoRH.Nombre.ToLower() && !td.IsDeleted);
            if (nombreExiste)
            {
                return Conflict($"Ya existe un tipo de documento con el nombre '{tipoDocumentoRH.Nombre}'.");
            }

            context.TipoDocumentoRH.Add(tipoDocumentoRH);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoDocumentoRH", new { id = tipoDocumentoRH.IdTipoDocumentoRh }, tipoDocumentoRH);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoDocumentoRH(int id, [FromBody] TipoDocumentoRH tipoDocumentoRH)
        {
            if (id != tipoDocumentoRH.IdTipoDocumentoRh)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoDocumentoToUpdate = await context.TipoDocumentoRH.FirstOrDefaultAsync(td => td.IdTipoDocumentoRh == id && !td.IsDeleted);
            if (tipoDocumentoToUpdate == null)
            {
                return NotFound("El tipo de documento no se encontro o ya ha sido eliminado.");
            }

            var nombreDuplicado = await context.TipoDocumentoRH.AnyAsync(td => td.Nombre.ToLower() == tipoDocumentoRH.Nombre.ToLower() && td.IdTipoDocumentoRh != id && !td.IsDeleted);
            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otro tipo de documento activo con el nombre '{tipoDocumentoRH.Nombre}'.");
            }

            tipoDocumentoToUpdate.Nombre = tipoDocumentoRH.Nombre;
            context.Entry(tipoDocumentoToUpdate).State = EntityState.Modified;
            context.Entry(tipoDocumentoToUpdate).Property(td => td.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoDocumentoRHExists(id))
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
        public async Task<IActionResult> DeleteTipoDocumentoRH(int id)
        {
            var tipoDocumento = await context.TipoDocumentoRH.FirstOrDefaultAsync(td => td.IdTipoDocumentoRh == id && !td.IsDeleted);
            if (tipoDocumento == null)
            {
                return NotFound("El tipo de documento no se encontro o ya ha sido eliminado.");
            }

            tipoDocumento.IsDeleted = true;
            context.Entry(tipoDocumento).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoDocumentoRHExists(int id)
        {
            return context.TipoDocumentoRH.Any(e => e.IdTipoDocumentoRh == id && !e.IsDeleted);
        }
    }
}
