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
    public class ContratoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ContratoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<ActionResult<IEnumerable<Contrato>>> GetContratosPorUsuario(Guid idUsuario)
        {
            var contratos = await context.Contrato
                .Where(c => c.IdUsuario == idUsuario)
                .Include(c => c.TipoContrato)
                .Include(c => c.EstadoContrato)
                .Include(c => c.DepartamentoRH)
                .ToListAsync();

            if (!contratos.Any())
            {
                return NotFound($"No se encontraron contratos para el usuario con ID '{idUsuario}'.");
            }

            return Ok(contratos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Contrato>> GetContrato(Guid id)
        {
            var contrato = await context.Contrato
                .Include(c => c.TipoContrato)
                .Include(c => c.EstadoContrato)
                .Include(c => c.DepartamentoRH)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contrato == null)
            {
                return NotFound("El contrato no se encontro.");
            }

            return Ok(contrato);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Contrato>>> GetTodosLosContratos()
        {
            return Ok(await context.Contrato
                .Include(c => c.TipoContrato)
                .Include(c => c.EstadoContrato)
                .Include(c => c.DepartamentoRH)
                .ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<Contrato>> PostContrato([FromBody] Contrato contrato)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await context.Usuario.AnyAsync(u => u.Id == contrato.IdUsuario && u.EsActivo))
            {
                return BadRequest($"El usuario con ID '{contrato.IdUsuario}' no existe o no esta activo.");
            }

            if (!await context.TipoContrato.AnyAsync(tc => tc.Id == contrato.IdTipoContrato && !tc.IsDeleted))
            {
                return BadRequest($"El tipo de contrato con ID '{contrato.IdTipoContrato}' no existe o ha sido eliminado.");
            }

            if (!await context.EstadoContrato.AnyAsync(ec => ec.Id == contrato.IdEstadoContrato && ec.EsActiva))
            {
                return BadRequest($"El estado de contrato con ID '{contrato.IdEstadoContrato}' no existe o no esta activo.");
            }

            if (contrato.IdDepartamentoRh.HasValue && !await context.DepartamentoRH.AnyAsync(d => d.Id == contrato.IdDepartamentoRh.Value && !d.IsDeleted))
            {
                return BadRequest($"El departamento de RH con ID '{contrato.IdDepartamentoRh.Value}' no existe o ha sido eliminado.");
            }

            context.Contrato.Add(contrato);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetContrato", new { id = contrato.Id }, contrato);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutContrato(Guid id, [FromBody] Contrato contrato)
        {
            if (id != contrato.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var contratoToUpdate = await context.Contrato.FindAsync(id);
            if (contratoToUpdate == null)
            {
                return NotFound("El contrato no se encontro.");
            }

            if (contrato.IdUsuario != contratoToUpdate.IdUsuario)
            {
                return BadRequest("No se puede cambiar el usuario de un contrato existente.");
            }

            context.Entry(contratoToUpdate).CurrentValues.SetValues(contrato);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ContratoExists(id))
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


        private bool ContratoExists(Guid id)
        {
            return context.Contrato.Any(e => e.Id == id);
        }
    }
}
