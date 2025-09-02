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
    public class GeoFeatureController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public GeoFeatureController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GeoFeature>>> GetTodasLasGeoFeatures()
        {
            return Ok(await context.GeoFeature.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GeoFeature>> GetGeoFeature(long id)
        {
            var geoFeature = await context.GeoFeature.FindAsync(id);

            if (geoFeature == null)
            {
                return NotFound("Caracteristica geografica no encontrada.");
            }

            return Ok(geoFeature);
        }

        [HttpGet("tipo/{tipo}")]
        public async Task<ActionResult<IEnumerable<GeoFeature>>> GetGeoFeaturesPorTipo(string tipo)
        {
            var geoFeatures = await context.GeoFeature
                .Where(gf => gf.TipoGeometria.NombreTipo == tipo.ToLower())
                .ToListAsync();

            if (!geoFeatures.Any())
            {
                return NotFound($"No se encontraron caracteristicas con el tipo de geometria '{tipo}'.");
            }

            return Ok(geoFeatures);
        }

        [HttpPost]
        public async Task<ActionResult<GeoFeature>> PostGeoFeature([FromBody] GeoFeature geoFeature)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            context.GeoFeature.Add(geoFeature);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetGeoFeature", new { id = geoFeature.Id }, geoFeature);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutGeoFeature(long id, [FromBody] GeoFeature geoFeature)
        {
            if (id != geoFeature.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            context.Entry(geoFeature).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GeoFeatureExists(id))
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
        public async Task<IActionResult> DeleteGeoFeature(long id)
        {
            var geoFeature = await context.GeoFeature.FindAsync(id);
            if (geoFeature == null)
            {
                return NotFound("Caracteristica geografica no encontrada.");
            }

            context.GeoFeature.Remove(geoFeature);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool GeoFeatureExists(long id)
        {
            return context.GeoFeature.Any(e => e.Id == id);
        }
    }
}
