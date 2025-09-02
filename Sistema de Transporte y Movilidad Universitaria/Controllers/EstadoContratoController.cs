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
    public class EstadoContratoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public EstadoContratoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EstadoContrato>>> GetEstadosContratoActivos()
        {
            return Ok(await context.EstadoContrato.Where(ec => ec.EsActiva).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EstadoContrato>> GetEstadoContrato(int id)
        {
            var estadoContrato = await context.EstadoContrato.FirstOrDefaultAsync(ec => ec.Id == id && ec.EsActiva);

            if (estadoContrato == null)
            {
                return NotFound("El estado de contrato no se encontró o no está activo.");
            }

            return Ok(estadoContrato);
        }

        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<EstadoContrato>> GetEstadoContratoPorNombre(string nombre)
        {
            var estadoContrato = await context.EstadoContrato.FirstOrDefaultAsync(ec => ec.Nombre.ToLower() == nombre.ToLower() && ec.EsActiva);

            if (estadoContrato == null)
            {
                return NotFound($"No se encontró un estado de contrato activo con el nombre '{nombre}'.");
            }

            return Ok(estadoContrato);
        }

        [HttpGet("admin/todos")]
        public async Task<ActionResult<IEnumerable<EstadoContrato>>> GetTodosLosEstadosContrato()
        {
            return Ok(await context.EstadoContrato.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<EstadoContrato>> PostEstadoContrato([FromBody] EstadoContrato estadoContrato)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.EstadoContrato.AnyAsync(ec => ec.Nombre.ToLower() == estadoContrato.Nombre.ToLower() && ec.EsActiva);
            if (nombreExiste)
            {
                return Conflict($"Ya existe un estado de contrato activo con el nombre '{estadoContrato.Nombre}'.");
            }

            context.EstadoContrato.Add(estadoContrato);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetEstadoContrato", new { id = estadoContrato.Id }, estadoContrato);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutEstadoContrato(int id, [FromBody] EstadoContrato estadoContrato)
        {
            if (id != estadoContrato.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var estadoContratoToUpdate = await context.EstadoContrato.FirstOrDefaultAsync(ec => ec.Id == id && ec.EsActiva);
            if (estadoContratoToUpdate == null)
            {
                return NotFound("El estado de contrato no se encontró o no está activo.");
            }

            var nombreDuplicado = await context.EstadoContrato.AnyAsync(ec => ec.Nombre.ToLower() == estadoContrato.Nombre.ToLower() && ec.Id != id && ec.EsActiva);
            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otro estado de contrato activo con el nombre '{estadoContrato.Nombre}'.");
            }

            estadoContratoToUpdate.Nombre = estadoContrato.Nombre;
            context.Entry(estadoContratoToUpdate).State = EntityState.Modified;
            context.Entry(estadoContratoToUpdate).Property(ec => ec.EsActiva).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstadoContratoExists(id))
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
        public async Task<IActionResult> DeleteEstadoContrato(int id)
        {
            var estadoContrato = await context.EstadoContrato.FirstOrDefaultAsync(ec => ec.Id == id && ec.EsActiva);
            if (estadoContrato == null)
            {
                return NotFound("El estado de contrato no se encontró o no está activo.");
            }

            estadoContrato.EsActiva = false;
            context.Entry(estadoContrato).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool EstadoContratoExists(int id)
        {
            return context.EstadoContrato.Any(e => e.Id == id && e.EsActiva);
        }
    }
}
