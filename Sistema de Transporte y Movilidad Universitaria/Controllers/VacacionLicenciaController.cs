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
    public class VacacionLicenciaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public VacacionLicenciaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<ActionResult<IEnumerable<VacacionLicencia>>> GetSolicitudesPorUsuario(Guid idUsuario)
        {
            var solicitudes = await context.VacacionLicencia
                .Where(vl => vl.IdUsuario == idUsuario)
                .Include(vl => vl.TipoAusencia)
                .ToListAsync();

            if (!solicitudes.Any())
            {
                return NotFound($"No se encontraron solicitudes para el usuario con ID '{idUsuario}'.");
            }

            return Ok(solicitudes);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VacacionLicencia>>> GetTodasLasSolicitudes()
        {
            return Ok(await context.VacacionLicencia
                .Include(vl => vl.Usuario)
                .Include(vl => vl.TipoAusencia)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VacacionLicencia>> GetVacacionLicencia(long id)
        {
            var solicitud = await context.VacacionLicencia
                .Include(vl => vl.Usuario)
                .Include(vl => vl.TipoAusencia)
                .FirstOrDefaultAsync(vl => vl.Id == id);

            if (solicitud == null)
            {
                return NotFound("Solicitud no encontrada.");
            }

            return Ok(solicitud);
        }

        [HttpPost]
        public async Task<ActionResult<VacacionLicencia>> PostVacacionLicencia([FromBody] VacacionLicencia vacacionLicencia)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await context.Usuario.AnyAsync(u => u.Id == vacacionLicencia.IdUsuario && u.EsActivo))
            {
                return BadRequest($"El usuario con ID '{vacacionLicencia.IdUsuario}' no existe o no esta activo.");
            }

            if (!await context.TipoAusencia.AnyAsync(ta => ta.Id == vacacionLicencia.IdTipoAusencia && !ta.IsDeleted))
            {
                return BadRequest($"El tipo de ausencia con ID '{vacacionLicencia.IdTipoAusencia}' no existe o ha sido eliminado.");
            }

            if (vacacionLicencia.FechaFin < vacacionLicencia.FechaInicio)
            {
                return BadRequest("La fecha de fin no puede ser anterior a la fecha de inicio.");
            }

            vacacionLicencia.Estado = "pendiente";

            context.VacacionLicencia.Add(vacacionLicencia);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetVacacionLicencia", new { id = vacacionLicencia.Id }, vacacionLicencia);
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> ActualizarEstadoVacacion(long id, [FromBody] string nuevoEstado)
        {
            var solicitud = await context.VacacionLicencia.FindAsync(id);
            if (solicitud == null)
            {
                return NotFound("Solicitud no encontrada.");
            }

            if (nuevoEstado.ToLower() != "aprobada" && nuevoEstado.ToLower() != "rechazada")
            {
                return BadRequest("El estado solo puede ser 'aprobada' o 'rechazada'.");
            }

            solicitud.Estado = nuevoEstado;
            context.Entry(solicitud).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VacacionLicenciaExists(id))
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
        private bool VacacionLicenciaExists(long id)
        {
            return context.VacacionLicencia.Any(e => e.Id == id);
        }
    }
}
