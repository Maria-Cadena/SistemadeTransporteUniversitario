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
    public class ZonaGeometriaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ZonaGeometriaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ZonaGeometria>>> GetTodasLasZonasGeometria()
        {
            return Ok(await context.ZonaGeometria.Include(zg => zg.TipoGeometria).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ZonaGeometria>> GetZonaGeometria(int id)
        {
            var zonaGeometria = await context.ZonaGeometria
                .Include(zg => zg.TipoGeometria)
                .FirstOrDefaultAsync(zg => zg.Id == id);

            if (zonaGeometria == null)
            {
                return NotFound("Zona de geometría no encontrada.");
            }

            return Ok(zonaGeometria);
        }

        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<ZonaGeometria>> GetZonaGeometriaPorNombre(string nombre)
        {
            var zonaGeometria = await context.ZonaGeometria
                .Include(zg => zg.TipoGeometria)
                .FirstOrDefaultAsync(zg => zg.NombreZona.ToLower() == nombre.ToLower());

            if (zonaGeometria == null)
            {
                return NotFound($"No se encontro una zona de geometría con el nombre '{nombre}'.");
            }

            return Ok(zonaGeometria);
        }

        [HttpPost]
        public async Task<ActionResult<ZonaGeometria>> PostZonaGeometria([FromBody] ZonaGeometria zonaGeometria)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.ZonaGeometria.AnyAsync(zg => zg.NombreZona.ToLower() == zonaGeometria.NombreZona.ToLower());
            if (nombreExiste)
            {
                return Conflict($"Ya existe una zona con el nombre '{zonaGeometria.NombreZona}'.");
            }

            if (zonaGeometria.IdTipoGeometria.HasValue && !await context.TipoGeometria.AnyAsync(tg => tg.Id == zonaGeometria.IdTipoGeometria.Value && !tg.IsDeleted))
            {
                return BadRequest($"El tipo de geometría con ID '{zonaGeometria.IdTipoGeometria.Value}' no existe o ha sido eliminado.");
            }

            context.ZonaGeometria.Add(zonaGeometria);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetZonaGeometria", new { id = zonaGeometria.Id }, zonaGeometria);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutZonaGeometria(int id, [FromBody] ZonaGeometria zonaGeometria)
        {
            if (id != zonaGeometria.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var zonaToUpdate = await context.ZonaGeometria.FindAsync(id);
            if (zonaToUpdate == null)
            {
                return NotFound("Zona de geometría no encontrada.");
            }

            var nombreDuplicado = await context.ZonaGeometria.AnyAsync(zg => zg.NombreZona.ToLower() == zonaGeometria.NombreZona.ToLower() && zg.Id != id);
            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otra zona con el nombre '{zonaGeometria.NombreZona}'.");
            }

            if (zonaGeometria.IdTipoGeometria.HasValue && !await context.TipoGeometria.AnyAsync(tg => tg.Id == zonaGeometria.IdTipoGeometria.Value && !tg.IsDeleted))
            {
                return BadRequest($"El tipo de geometría con ID '{zonaGeometria.IdTipoGeometria.Value}' no existe o ha sido eliminado.");
            }

            context.Entry(zonaToUpdate).CurrentValues.SetValues(zonaGeometria);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ZonaGeometriaExists(id))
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
        public async Task<IActionResult> DeleteZonaGeometria(int id)
        {
            var zonaGeometria = await context.ZonaGeometria.FindAsync(id);
            if (zonaGeometria == null)
            {
                return NotFound("Zona de geometría no encontrada.");
            }

            context.ZonaGeometria.Remove(zonaGeometria);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool ZonaGeometriaExists(int id)
        {
            return context.ZonaGeometria.Any(e => e.Id == id);
        }
    }
}
