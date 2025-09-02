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
    public class TipoGeometriaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoGeometriaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoGeometria>>> GetTiposGeometriaActivos()
        {
            return Ok(await context.TipoGeometria.Where(tg => !tg.IsDeleted).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TipoGeometria>> GetTipoGeometria(int id)
        {
            var tipoGeometria = await context.TipoGeometria.FirstOrDefaultAsync(tg => tg.Id == id && !tg.IsDeleted);

            if (tipoGeometria == null)
            {
                return NotFound("El tipo de geometría no se encontró o ha sido eliminado.");
            }

            return Ok(tipoGeometria);
        }

        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<TipoGeometria>> GetTipoGeometriaPorNombre(string nombre)
        {
            var tipoGeometria = await context.TipoGeometria.FirstOrDefaultAsync(tg => tg.NombreTipo.ToLower() == nombre.ToLower() && !tg.IsDeleted);

            if (tipoGeometria == null)
            {
                return NotFound($"No se encontró un tipo de geometría activo con el nombre '{nombre}'.");
            }

            return Ok(tipoGeometria);
        }

        [HttpGet("admin/todos")]
        public async Task<ActionResult<IEnumerable<TipoGeometria>>> GetTodosLosTiposGeometria()
        {
            return Ok(await context.TipoGeometria.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<TipoGeometria>> PostTipoGeometria([FromBody] TipoGeometria tipoGeometria)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoGeometria.AnyAsync(tg => tg.NombreTipo.ToLower() == tipoGeometria.NombreTipo.ToLower() && !tg.IsDeleted);
            if (nombreExiste)
            {
                return Conflict($"Ya existe un tipo de geometría con el nombre '{tipoGeometria.NombreTipo}'.");
            }

            context.TipoGeometria.Add(tipoGeometria);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoGeometria", new { id = tipoGeometria.Id }, tipoGeometria);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoGeometria(int id, [FromBody] TipoGeometria tipoGeometria)
        {
            if (id != tipoGeometria.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoGeometriaToUpdate = await context.TipoGeometria.FirstOrDefaultAsync(tg => tg.Id == id && !tg.IsDeleted);
            if (tipoGeometriaToUpdate == null)
            {
                return NotFound("El tipo de geometría no se encontró o ya ha sido eliminado.");
            }

            var nombreDuplicado = await context.TipoGeometria.AnyAsync(tg => tg.NombreTipo.ToLower() == tipoGeometria.NombreTipo.ToLower() && tg.Id != id && !tg.IsDeleted);
            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otro tipo de geometría activo con el nombre '{tipoGeometria.NombreTipo}'.");
            }

            tipoGeometriaToUpdate.NombreTipo = tipoGeometria.NombreTipo;
            context.Entry(tipoGeometriaToUpdate).State = EntityState.Modified;
            context.Entry(tipoGeometriaToUpdate).Property(tg => tg.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoGeometriaExists(id))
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
        public async Task<IActionResult> DeleteTipoGeometria(int id)
        {
            var tipoGeometria = await context.TipoGeometria.FirstOrDefaultAsync(tg => tg.Id == id && !tg.IsDeleted);
            if (tipoGeometria == null)
            {
                return NotFound("El tipo de geometría no se encontró o ya ha sido eliminado.");
            }

            tipoGeometria.IsDeleted = true;
            context.Entry(tipoGeometria).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoGeometriaExists(int id)
        {
            return context.TipoGeometria.Any(e => e.Id == id && !e.IsDeleted);
        }
    }
}
