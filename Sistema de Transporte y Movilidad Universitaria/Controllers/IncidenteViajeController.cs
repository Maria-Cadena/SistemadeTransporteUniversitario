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
    public class IncidenteViajeController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public IncidenteViajeController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/IncidenteViaje
        [HttpGet]
        public async Task<ActionResult<IEnumerable<IncidenteViaje>>> GetIncidentesViaje()
        {
            return Ok(await context.IncidenteViaje.ToListAsync());
        }

        // GET: api/IncidenteViaje/5
        [HttpGet("{id}")]
        public async Task<ActionResult<IncidenteViaje>> GetIncidenteViaje(long id)
        {
            var incidente = await context.IncidenteViaje.FindAsync(id);

            if (incidente == null)
            {
                return NotFound("Incidente de viaje no encontrado.");
            }

            return Ok(incidente);
        }

        // GET: api/IncidenteViaje/viaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("viaje/{idViaje}")]
        public async Task<ActionResult<IEnumerable<IncidenteViaje>>> GetIncidentesPorViaje(Guid idViaje)
        {
            var incidentes = await context.IncidenteViaje
                                           .Where(i => i.IdViaje == idViaje)
                                           .OrderByDescending(i => i.Timestamp)
                                           .ToListAsync();

            if (!incidentes.Any())
            {
                return NotFound($"No se encontraron incidentes para el viaje con ID '{idViaje}'.");
            }

            return Ok(incidentes);
        }

        // GET: api/IncidenteViaje/tipo/1
        [HttpGet("tipo/{idTipoIncidente}")]
        public async Task<ActionResult<IEnumerable<IncidenteViaje>>> GetIncidentesPorTipo(int idTipoIncidente)
        {
            var incidentes = await context.IncidenteViaje
                                           .Where(i => i.IdTipoIncidente == idTipoIncidente)
                                           .OrderByDescending(i => i.Timestamp)
                                           .ToListAsync();

            if (!incidentes.Any())
            {
                return NotFound($"No se encontraron incidentes para el tipo de incidente con ID '{idTipoIncidente}'.");
            }

            return Ok(incidentes);
        }

        // POST: api/IncidenteViaje
        [HttpPost]
        public async Task<ActionResult<IncidenteViaje>> PostIncidenteViaje([FromBody] IncidenteViaje incidenteViaje)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var viajeExiste = await context.Viaje.AnyAsync(v => v.Id == incidenteViaje.IdViaje);
            if (!viajeExiste)
            {
                return BadRequest($"El viaje con ID '{incidenteViaje.IdViaje}' no existe.");
            }

            if (incidenteViaje.IdTipoIncidente.HasValue)
            {
                var tipoIncidenteExiste = await context.TipoIncidente.AnyAsync(ti => ti.Id == incidenteViaje.IdTipoIncidente.Value);
                if (!tipoIncidenteExiste)
                {
                    return BadRequest($"El tipo de incidente con ID '{incidenteViaje.IdTipoIncidente.Value}' no existe.");
                }
            }

            // La lógica de negocio para registrar incidentes es que deben ser para viajes en curso o finalizados.
            var viaje = await context.Viaje.FindAsync(incidenteViaje.IdViaje);
            if (viaje.EstadoViaje != "en_curso" && viaje.EstadoViaje != "finalizado")
            {
                return BadRequest($"No se puede registrar un incidente en un viaje con estado '{viaje.EstadoViaje}'. El viaje debe estar en estado 'en_curso' o 'finalizado'.");
            }

            incidenteViaje.Timestamp = DateTime.UtcNow;

            context.IncidenteViaje.Add(incidenteViaje);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetIncidenteViaje", new { id = incidenteViaje.Id }, incidenteViaje);
        }

        // PUT: api/IncidenteViaje/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutIncidenteViaje(long id, [FromBody] IncidenteViaje incidenteViaje)
        {
            if (id != incidenteViaje.Id)
            {
                return BadRequest("El ID del incidente no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var incidenteToUpdate = await context.IncidenteViaje.FindAsync(id);
            if (incidenteToUpdate == null)
            {
                return NotFound("Incidente de viaje no encontrado.");
            }

            // Validaciones para cambios en claves foráneas
            if (incidenteToUpdate.IdViaje != incidenteViaje.IdViaje)
            {
                var viajeExiste = await context.Viaje.AnyAsync(v => v.Id == incidenteViaje.IdViaje);
                if (!viajeExiste)
                {
                    return BadRequest($"El viaje con ID '{incidenteViaje.IdViaje}' no existe.");
                }
            }
            if (incidenteToUpdate.IdTipoIncidente != incidenteViaje.IdTipoIncidente)
            {
                if (incidenteViaje.IdTipoIncidente.HasValue && !await context.TipoIncidente.AnyAsync(ti => ti.Id == incidenteViaje.IdTipoIncidente.Value))
                {
                    return BadRequest($"El tipo de incidente con ID '{incidenteViaje.IdTipoIncidente.Value}' no existe.");
                }
            }

            // Se actualizan los campos modificables
            incidenteToUpdate.IdTipoIncidente = incidenteViaje.IdTipoIncidente;
            incidenteToUpdate.Descripcion = incidenteViaje.Descripcion;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.IncidenteViaje.AnyAsync(e => e.Id == id))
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

    }
}
