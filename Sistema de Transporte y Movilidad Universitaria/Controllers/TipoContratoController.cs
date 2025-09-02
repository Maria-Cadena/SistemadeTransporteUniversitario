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
    public class TipoContratoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoContratoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoContrato>>> GetTiposContratoActivos()
        {
            return Ok(await context.TipoContrato.Where(tc => !tc.IsDeleted).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TipoContrato>> GetTipoContrato(int id)
        {
            var tipoContrato = await context.TipoContrato.FirstOrDefaultAsync(tc => tc.Id == id && !tc.IsDeleted);

            if (tipoContrato == null)
            {
                return NotFound("El tipo de contrato no se encontró o ha sido eliminado.");
            }

            return Ok(tipoContrato);
        }

        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<TipoContrato>> GetTipoContratoPorNombre(string nombre)
        {
            var tipoContrato = await context.TipoContrato.FirstOrDefaultAsync(tc => tc.Nombre.ToLower() == nombre.ToLower() && !tc.IsDeleted);

            if (tipoContrato == null)
            {
                return NotFound($"No se encontró un tipo de contrato activo con el nombre '{nombre}'.");
            }

            return Ok(tipoContrato);
        }

        [HttpGet("admin/todos")]
        public async Task<ActionResult<IEnumerable<TipoContrato>>> GetTodosLosTiposContrato()
        {
            return Ok(await context.TipoContrato.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<TipoContrato>> PostTipoContrato([FromBody] TipoContrato tipoContrato)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoContrato.AnyAsync(tc => tc.Nombre.ToLower() == tipoContrato.Nombre.ToLower() && !tc.IsDeleted);
            if (nombreExiste)
            {
                return Conflict($"Ya existe un tipo de contrato con el nombre '{tipoContrato.Nombre}'.");
            }

            context.TipoContrato.Add(tipoContrato);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoContrato", new { id = tipoContrato.Id }, tipoContrato);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoContrato(int id, [FromBody] TipoContrato tipoContrato)
        {
            if (id != tipoContrato.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoContratoToUpdate = await context.TipoContrato.FirstOrDefaultAsync(tc => tc.Id == id && !tc.IsDeleted);
            if (tipoContratoToUpdate == null)
            {
                return NotFound("El tipo de contrato no se encontró o ya ha sido eliminado.");
            }

            var nombreDuplicado = await context.TipoContrato.AnyAsync(tc => tc.Nombre.ToLower() == tipoContrato.Nombre.ToLower() && tc.Id != id && !tc.IsDeleted);
            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otro tipo de contrato activo con el nombre '{tipoContrato.Nombre}'.");
            }

            tipoContratoToUpdate.Nombre = tipoContrato.Nombre;
            context.Entry(tipoContratoToUpdate).State = EntityState.Modified;
            context.Entry(tipoContratoToUpdate).Property(tc => tc.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoContratoExists(id))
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
        public async Task<IActionResult> DeleteTipoContrato(int id)
        {
            var tipoContrato = await context.TipoContrato.FirstOrDefaultAsync(tc => tc.Id == id && !tc.IsDeleted);
            if (tipoContrato == null)
            {
                return NotFound("El tipo de contrato no se encontró o ya ha sido eliminado.");
            }

            tipoContrato.IsDeleted = true;
            context.Entry(tipoContrato).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoContratoExists(int id)
        {
            return context.TipoContrato.Any(e => e.Id == id && !e.IsDeleted);
        }
    }
}
