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
    public class MapLayerController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public MapLayerController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MapLayer>>> GetCapasVisibles()
        {
            return Ok(await context.MapLayer.Where(ml => ml.Visibilidad).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MapLayer>> GetMapLayer(int id)
        {
            var mapLayer = await context.MapLayer.FirstOrDefaultAsync(ml => ml.Id == id && ml.Visibilidad);

            if (mapLayer == null)
            {
                return NotFound("La capa no se encontro o no esta visible.");
            }

            return Ok(mapLayer);
        }

        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<MapLayer>> GetMapLayerPorNombre(string nombre)
        {
            var mapLayer = await context.MapLayer.FirstOrDefaultAsync(ml => ml.NombreCapa.ToLower() == nombre.ToLower() && ml.Visibilidad);

            if (mapLayer == null)
            {
                return NotFound($"No se encontro una capa visible con el nombre '{nombre}'.");
            }

            return Ok(mapLayer);
        }

        [HttpGet("admin/todos")]
        public async Task<ActionResult<IEnumerable<MapLayer>>> GetTodasLasCapas()
        {
            return Ok(await context.MapLayer.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<MapLayer>> PostMapLayer([FromBody] MapLayer mapLayer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.MapLayer.AnyAsync(ml => ml.NombreCapa.ToLower() == mapLayer.NombreCapa.ToLower() && ml.Visibilidad);
            if (nombreExiste)
            {
                return Conflict($"Ya existe una capa visible con el nombre '{mapLayer.NombreCapa}'.");
            }

            context.MapLayer.Add(mapLayer);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetMapLayer", new { id = mapLayer.Id }, mapLayer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutMapLayer(int id, [FromBody] MapLayer mapLayer)
        {
            if (id != mapLayer.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var mapLayerToUpdate = await context.MapLayer.FirstOrDefaultAsync(ml => ml.Id == id && ml.Visibilidad);
            if (mapLayerToUpdate == null)
            {
                return NotFound("La capa no se encontro o no esta visible.");
            }

            var nombreDuplicado = await context.MapLayer.AnyAsync(ml => ml.NombreCapa.ToLower() == mapLayer.NombreCapa.ToLower() && ml.Id != id && ml.Visibilidad);
            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otra capa visible con el nombre '{mapLayer.NombreCapa}'.");
            }

            mapLayerToUpdate.NombreCapa = mapLayer.NombreCapa;
            mapLayerToUpdate.Descripcion = mapLayer.Descripcion;
            mapLayerToUpdate.Visibilidad = mapLayer.Visibilidad;
            context.Entry(mapLayerToUpdate).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MapLayerExists(id))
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
        public async Task<IActionResult> DeleteMapLayer(int id)
        {
            var mapLayer = await context.MapLayer.FirstOrDefaultAsync(ml => ml.Id == id && ml.Visibilidad);
            if (mapLayer == null)
            {
                return NotFound("La capa no se encontro o no esta visible.");
            }

            mapLayer.Visibilidad = false;
            context.Entry(mapLayer).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool MapLayerExists(int id)
        {
            return context.MapLayer.Any(e => e.Id == id && e.Visibilidad);
        }
    }
}
