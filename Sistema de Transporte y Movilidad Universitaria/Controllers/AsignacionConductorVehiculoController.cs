using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
    public class AsignacionConductorVehiculoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public AsignacionConductorVehiculoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/AsignacionConductorVehiculo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AsignacionConductorVehiculo>>> GetAsignaciones()
        {
            // Solo retorna las asignaciones que no han sido marcadas como eliminadas.
            return Ok(await context.AsignacionConductorVehiculo.Where(a => !a.IsDeleted).ToListAsync());
        }

        // GET: api/AsignacionConductorVehiculo/5a7f9a1f-4b8c-4c9f-8d2b-6f8e7c1a9b0c
        [HttpGet("{id}")]
        public async Task<ActionResult<AsignacionConductorVehiculo>> GetAsignacion(Guid id)
        {
            // Encuentra la asignación y se asegura de que no esté eliminada.
            var asignacion = await context.AsignacionConductorVehiculo.FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);

            if (asignacion == null)
            {
                return NotFound("Asignación no encontrada.");
            }

            return Ok(asignacion);
        }

        // POST: api/AsignacionConductorVehiculo
        [HttpPost]
        public async Task<ActionResult<AsignacionConductorVehiculo>> PostAsignacion([FromBody] AsignacionConductorVehiculoDto asignacionDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var viajeExiste = await context.Viaje.AnyAsync(v => v.Id == asignacionDto.IdViaje);
            if (!viajeExiste)
            {
                return BadRequest($"El viaje con ID '{asignacionDto.IdViaje}' no existe.");
            }

            var conductorExiste = await context.Conductor.AnyAsync(c => c.Id == asignacionDto.IdConductor);
            if (!conductorExiste)
            {
                return BadRequest($"El conductor con ID '{asignacionDto.IdConductor}' no existe.");
            }

            var vehiculoExiste = await context.Vehiculo.AnyAsync(v => v.Id == asignacionDto.IdVehiculo);
            if (!vehiculoExiste)
            {
                return BadRequest($"El vehículo con ID '{asignacionDto.IdVehiculo}' no existe.");
            }

            var asignacionDuplicada = await context.AsignacionConductorVehiculo.AnyAsync(a =>
                a.IdViaje == asignacionDto.IdViaje &&
                a.IdConductor == asignacionDto.IdConductor &&
                a.IdVehiculo == asignacionDto.IdVehiculo &&
                !a.IsDeleted);
            if (asignacionDuplicada)
            {
                return BadRequest("Ya existe una asignación idéntica.");
            }

            var asignacion = new AsignacionConductorVehiculo
            {
                IdViaje = asignacionDto.IdViaje,
                IdConductor = asignacionDto.IdConductor,
                IdVehiculo = asignacionDto.IdVehiculo,
                IsDeleted = false 
            };

            context.AsignacionConductorVehiculo.Add(asignacion);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetAsignacion", new { id = asignacion.Id }, asignacion);
        }
        // PUT: api/AsignacionConductorVehiculo/5a7f9a1f-4b8c-4c9f-8d2b-6f8e7c1a9b0c
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsignacion(Guid id, [FromBody] AsignacionConductorVehiculo asignacion)
        {
            if (id != asignacion.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            // Validar si el modelo es válido
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Cargar la asignación existente para verificar su existencia
            var asignacionToUpdate = await context.AsignacionConductorVehiculo.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
            if (asignacionToUpdate == null)
            {
                return NotFound("Asignación no encontrada.");
            }

            // Validar la existencia de las entidades relacionadas para la actualización.
            var viajeExiste = await context.Viaje.AnyAsync(v => v.Id == asignacion.IdViaje);
            if (!viajeExiste)
            {
                return BadRequest($"El viaje con ID '{asignacion.IdViaje}' no existe.");
            }

            var conductorExiste = await context.Conductor.AnyAsync(c => c.Id == asignacion.IdConductor);
            if (!conductorExiste)
            {
                return BadRequest($"El conductor con ID '{asignacion.IdConductor}' no existe.");
            }

            var vehiculoExiste = await context.Vehiculo.AnyAsync(v => v.Id == asignacion.IdVehiculo);
            if (!vehiculoExiste)
            {
                return BadRequest($"El vehículo con ID '{asignacion.IdVehiculo}' no existe.");
            }

            // Validar si la nueva asignación ya existe para otro registro
            var asignacionDuplicada = await context.AsignacionConductorVehiculo.AnyAsync(a =>
                a.Id != id &&
                a.IdViaje == asignacion.IdViaje &&
                a.IdConductor == asignacion.IdConductor &&
                a.IdVehiculo == asignacion.IdVehiculo &&
                !a.IsDeleted);
            if (asignacionDuplicada)
            {
                return BadRequest("Ya existe una asignación idéntica.");
            }

            // Mantener el estado de 'IsDeleted' si no se proporciona
            asignacion.IsDeleted = asignacionToUpdate.IsDeleted;

            // Marcar la entidad como modificada y guardar cambios.
            context.Entry(asignacion).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.AsignacionConductorVehiculo.AnyAsync(e => e.Id == id))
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

        // DELETE: api/AsignacionConductorVehiculo/5a7f9a1f-4b8c-4c9f-8d2b-6f8e7c1a9b0c
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsignacion(Guid id)
        {
            var asignacion = await context.AsignacionConductorVehiculo.FindAsync(id);
            if (asignacion == null)
            {
                return NotFound("Asignación no encontrada.");
            }

            // Realiza la eliminación suave: marca el registro como eliminado
            asignacion.IsDeleted = true;
            await context.SaveChangesAsync();

            return NoContent();
        }
        public class AsignacionConductorVehiculoDto
        {
            [Required(ErrorMessage = "El ID del viaje es obligatorio.")]
            public Guid IdViaje { get; set; }

            [Required(ErrorMessage = "El ID del conductor es obligatorio.")]
            public long IdConductor { get; set; }

            [Required(ErrorMessage = "El ID del vehículo es obligatorio.")]
            public int IdVehiculo { get; set; }
        }
    }
}
