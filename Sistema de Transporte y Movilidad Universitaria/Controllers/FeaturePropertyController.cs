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
    public class FeaturePropertyController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public FeaturePropertyController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("feature/{idFeature}")]
        public async Task<ActionResult<IEnumerable<FeatureProperty>>> GetPropiedadesPorFeature(long idFeature)
        {
            var propiedades = await context.FeatureProperty
                .Where(fp => fp.IdFeature == idFeature)
                .ToListAsync();

            if (!propiedades.Any())
            {
                return NotFound($"No se encontraron propiedades para el feature con ID '{idFeature}'.");
            }

            return Ok(propiedades);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FeatureProperty>> GetFeatureProperty(long id)
        {
            var propiedad = await context.FeatureProperty.FindAsync(id);

            if (propiedad == null)
            {
                return NotFound("Propiedad no encontrada.");
            }

            return Ok(propiedad);
        }

        [HttpPost]
        public async Task<ActionResult<FeatureProperty>> PostFeatureProperty([FromBody] FeatureProperty featureProperty)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await context.GeoFeature.AnyAsync(gf => gf.Id == featureProperty.IdFeature))
            {
                return BadRequest($"El feature con ID '{featureProperty.IdFeature}' no existe.");
            }

            context.FeatureProperty.Add(featureProperty);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetFeatureProperty", new { id = featureProperty.Id }, featureProperty);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutFeatureProperty(long id, [FromBody] FeatureProperty featureProperty)
        {
            if (id != featureProperty.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var propiedadToUpdate = await context.FeatureProperty.FindAsync(id);
            if (propiedadToUpdate == null)
            {
                return NotFound("Propiedad no encontrada.");
            }

            context.Entry(propiedadToUpdate).CurrentValues.SetValues(featureProperty);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FeaturePropertyExists(id))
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
        public async Task<IActionResult> DeleteFeatureProperty(long id)
        {
            var propiedad = await context.FeatureProperty.FindAsync(id);
            if (propiedad == null)
            {
                return NotFound("Propiedad no encontrada.");
            }

            context.FeatureProperty.Remove(propiedad);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool FeaturePropertyExists(long id)
        {
            return context.FeatureProperty.Any(e => e.Id == id);
        }
    }
}
