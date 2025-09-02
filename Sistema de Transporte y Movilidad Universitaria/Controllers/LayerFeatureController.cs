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
    public class LayerFeatureController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public LayerFeatureController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("layer/{idLayer}")]
        public async Task<ActionResult<IEnumerable<LayerFeature>>> GetFeaturesPorLayer(int idLayer)
        {
            var layerFeatures = await context.LayerFeature
                .Where(lf => lf.IdLayer == idLayer)
                .Include(lf => lf.GeoFeature)
                .ToListAsync();

            if (!layerFeatures.Any())
            {
                return NotFound($"No se encontraron características para la capa con ID '{idLayer}'.");
            }

            return Ok(layerFeatures);
        }

        [HttpGet("feature/{idFeature}")]
        public async Task<ActionResult<IEnumerable<LayerFeature>>> GetLayersPorFeature(long idFeature)
        {
            var layerFeatures = await context.LayerFeature
                .Where(lf => lf.IdFeature == idFeature)
                .Include(lf => lf.MapLayer)
                .ToListAsync();

            if (!layerFeatures.Any())
            {
                return NotFound($"No se encontraron capas asociadas a la característica con ID '{idFeature}'.");
            }

            return Ok(layerFeatures);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LayerFeature>>> GetTodasLasAsociaciones()
        {
            return Ok(await context.LayerFeature
                .Include(lf => lf.MapLayer)
                .Include(lf => lf.GeoFeature)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LayerFeature>> GetLayerFeature(int id)
        {
            var layerFeature = await context.LayerFeature
                .Include(lf => lf.MapLayer)
                .Include(lf => lf.GeoFeature)
                .FirstOrDefaultAsync(lf => lf.Id == id);

            if (layerFeature == null)
            {
                return NotFound("Asociacion no encontrada.");
            }

            return Ok(layerFeature);
        }

        [HttpPost]
        public async Task<ActionResult<LayerFeature>> PostLayerFeature([FromBody] LayerFeature layerFeature)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await context.MapLayer.AnyAsync(ml => ml.Id == layerFeature.IdLayer))
            {
                return BadRequest($"La capa de mapa con ID '{layerFeature.IdLayer}' no existe.");
            }

            if (!await context.GeoFeature.AnyAsync(gf => gf.Id == layerFeature.IdFeature))
            {
                return BadRequest($"La caracteristica geografica con ID '{layerFeature.IdFeature}' no existe.");
            }

            var existeAsociacion = await context.LayerFeature.AnyAsync(lf => lf.IdLayer == layerFeature.IdLayer && lf.IdFeature == layerFeature.IdFeature);
            if (existeAsociacion)
            {
                return Conflict("La caracteristica ya esta asociada a esta capa.");
            }

            context.LayerFeature.Add(layerFeature);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetLayerFeature", new { id = layerFeature.Id }, layerFeature);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLayerFeature(int id)
        {
            var layerFeature = await context.LayerFeature.FindAsync(id);
            if (layerFeature == null)
            {
                return NotFound("Asociacion no encontrada.");
            }

            context.LayerFeature.Remove(layerFeature);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool LayerFeatureExists(int id)
        {
            return context.LayerFeature.Any(e => e.Id == id);
        }
    }
}
