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
    public class CoordenadaZonaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CoordenadaZonaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("zona/{idZonaGeometria}")]
        public async Task<ActionResult<IEnumerable<CoordenadaZona>>> GetCoordenadasPorZona(int idZonaGeometria)
        {
            var coordenadas = await context.CoordenadaZona
                .Where(cz => cz.IdZonaGeometria == idZonaGeometria)
                .OrderBy(cz => cz.Orden)
                .ToListAsync();

            if (!coordenadas.Any())
            {
                return NotFound($"No se encontraron coordenadas para la zona con ID '{idZonaGeometria}'.");
            }

            return Ok(coordenadas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CoordenadaZona>> GetCoordenadaZona(long id)
        {
            var coordenada = await context.CoordenadaZona.FindAsync(id);

            if (coordenada == null)
            {
                return NotFound("Coordenada de zona no encontrada.");
            }

            return Ok(coordenada);
        }

        [HttpPost]
        public async Task<ActionResult<CoordenadaZona>> PostCoordenadaZona([FromBody] CoordenadaZona coordenadaZona)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await context.ZonaGeometria.AnyAsync(zg => zg.Id == coordenadaZona.IdZonaGeometria))
            {
                return BadRequest($"La zona de geometría con ID '{coordenadaZona.IdZonaGeometria}' no existe.");
            }

            context.CoordenadaZona.Add(coordenadaZona);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCoordenadaZona", new { id = coordenadaZona.Id }, coordenadaZona);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCoordenadaZona(long id, [FromBody] CoordenadaZona coordenadaZona)
        {
            if (id != coordenadaZona.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var coordenadaToUpdate = await context.CoordenadaZona.FindAsync(id);
            if (coordenadaToUpdate == null)
            {
                return NotFound("Coordenada de zona no encontrada.");
            }

            if (coordenadaZona.IdZonaGeometria != coordenadaToUpdate.IdZonaGeometria)
            {
                return BadRequest("No se puede cambiar la zona de una coordenada existente.");
            }

            context.Entry(coordenadaToUpdate).CurrentValues.SetValues(coordenadaZona);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CoordenadaZonaExists(id))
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
        public async Task<IActionResult> DeleteCoordenadaZona(long id)
        {
            var coordenada = await context.CoordenadaZona.FindAsync(id);
            if (coordenada == null)
            {
                return NotFound("Coordenada de zona no encontrada.");
            }

            context.CoordenadaZona.Remove(coordenada);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool CoordenadaZonaExists(long id)
        {
            return context.CoordenadaZona.Any(e => e.Id == id);
        }
    }
}
