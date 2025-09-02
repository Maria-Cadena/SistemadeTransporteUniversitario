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
    public class AsignacionBeneficioController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public AsignacionBeneficioController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("contrato/{idContrato}")]
        public async Task<ActionResult<IEnumerable<AsignacionBeneficio>>> GetAsignacionesPorContrato(Guid idContrato)
        {
            var asignaciones = await context.AsignacionBeneficio
                .Where(ab => ab.IdContrato == idContrato)
                .Include(ab => ab.Beneficio)
                .ToListAsync();

            if (!asignaciones.Any())
            {
                return NotFound($"No se encontraron asignaciones de beneficios para el contrato con ID '{idContrato}'.");
            }

            return Ok(asignaciones);
        }

        [HttpGet("beneficio/{idBeneficio}")]
        public async Task<ActionResult<IEnumerable<AsignacionBeneficio>>> GetAsignacionesPorBeneficio(int idBeneficio)
        {
            var asignaciones = await context.AsignacionBeneficio
                .Where(ab => ab.IdBeneficio == idBeneficio)
                .Include(ab => ab.Contrato)
                .ToListAsync();

            if (!asignaciones.Any())
            {
                return NotFound($"No se encontraron asignaciones para el beneficio con ID '{idBeneficio}'.");
            }

            return Ok(asignaciones);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AsignacionBeneficio>>> GetTodasLasAsignaciones()
        {
            return Ok(await context.AsignacionBeneficio
                .Include(ab => ab.Contrato)
                .Include(ab => ab.Beneficio)
                .ToListAsync());
        }
        //Asignaicon activas
        [HttpGet("activa")]
        public async Task<ActionResult<IEnumerable<AsignacionBeneficio>>> GetAsignaciones()
        {
            return Ok(await context.AsignacionBeneficio.Where(ab => !ab.IsDeleted).ToListAsync());
        }

        [HttpGet("activa/{id}")]
        public async Task<ActionResult<AsignacionBeneficio>> GetAsignacion(long id)
        {
            var asignacion = await context.AsignacionBeneficio.FirstOrDefaultAsync(ab => ab.Id == id && !ab.IsDeleted);

            if (asignacion == null)
            {
                return NotFound("Asignación de beneficio no encontrada.");
            }

            return Ok(asignacion);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<AsignacionBeneficio>> GetAsignacionBeneficio(long id)
        {
            var asignacion = await context.AsignacionBeneficio
                .Include(ab => ab.Contrato)
                .Include(ab => ab.Beneficio)
                .FirstOrDefaultAsync(ab => ab.Id == id);

            if (asignacion == null)
            {
                return NotFound("Asignacion de beneficio no encontrada.");
            }

            return Ok(asignacion);
        }

        [HttpPost]
        public async Task<ActionResult<AsignacionBeneficio>> PostAsignacionBeneficio([FromBody] AsignacionBeneficioDto asignacionBeneficioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await context.Contrato.AnyAsync(c => c.Id == asignacionBeneficioDto.IdContrato))
            {
                return BadRequest($"El contrato con ID '{asignacionBeneficioDto.IdContrato}' no existe.");
            }

            if (!await context.Beneficio.AnyAsync(b => b.Id == asignacionBeneficioDto.IdBeneficio && !b.IsDeleted))
            {
                return BadRequest($"El beneficio con ID '{asignacionBeneficioDto.IdBeneficio}' no existe o ha sido eliminado.");
            }

            var asignacionBeneficio = new AsignacionBeneficio
            {
                IdContrato = asignacionBeneficioDto.IdContrato,
                IdBeneficio = asignacionBeneficioDto.IdBeneficio,
                FechaAsignacion = asignacionBeneficioDto.FechaAsignacion,
                IsDeleted = false,
                FechaEliminacion = null
            };

            context.AsignacionBeneficio.Add(asignacionBeneficio);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetAsignacionBeneficio", new { id = asignacionBeneficio.Id }, asignacionBeneficio);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsignacion(long id)
        {
            var asignacion = await context.AsignacionBeneficio.FindAsync(id);
            if (asignacion == null)
            {
                return NotFound("Asignación de beneficio no encontrada.");
            }

            asignacion.IsDeleted = true;
            asignacion.FechaEliminacion = DateTime.Now; // Se añade la fecha de eliminación
            await context.SaveChangesAsync();

            return NoContent();
        }
        public class AsignacionBeneficioDto
        {
            [Required(ErrorMessage = "El contrato es obligatorio.")]
            public Guid IdContrato { get; set; }

            [Required(ErrorMessage = "El beneficio es obligatorio.")]
            public int IdBeneficio { get; set; }

            [Required(ErrorMessage = "La fecha de asignación es obligatoria.")]
            [DataType(DataType.Date)]
            public DateTime FechaAsignacion { get; set; }
        }
    }
}
