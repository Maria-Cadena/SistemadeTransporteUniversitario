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
    public class ReembolsoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ReembolsoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }


        // GET: api/Reembolso
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reembolso>>> GetReembolsos()
        {
            return Ok(await context.Reembolso.ToListAsync());
        }

        // GET: api/Reembolso/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("{id}")]
        public async Task<ActionResult<Reembolso>> GetReembolso(Guid id)
        {
            var reembolso = await context.Reembolso.FindAsync(id);

            if (reembolso == null)
            {
                return NotFound("No se encontro el reembolso.");
            }

            return Ok(reembolso);
        }

        // GET: api/Reembolso/transaccion/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("transaccion/{idTransaccion}")]
        public async Task<ActionResult<IEnumerable<Reembolso>>> GetReembolsosPorTransaccion(Guid idTransaccion)
        {
            var reembolsos = await context.Reembolso
                                         .Where(r => r.IdTransaccion == idTransaccion)
                                         .ToListAsync();

            if (!reembolsos.Any())
            {
                return NotFound($"No se encontraron reembolsos para la transacción con ID '{idTransaccion}'.");
            }

            return Ok(reembolsos);
        }

        // POST: api/Reembolso
        [HttpPost]
        public async Task<ActionResult<Reembolso>> PostReembolso([FromBody] Reembolso reembolso)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var transaccion = await context.TransaccionPago.FindAsync(reembolso.IdTransaccion);
            if (transaccion == null)
            {
                return BadRequest($"No se encontro la transacción con el ID '{reembolso.IdTransaccion}'.");
            }

            if (transaccion.EstadoTransaccion != "completado")
            {
                return BadRequest("Solo se pueden procesar reembolsos para transacciones con estado 'completado'.");
            }

            if (reembolso.MontoReembolso > transaccion.MontoTransaccion)
            {
                return BadRequest($"El monto del reembolso ({reembolso.MontoReembolso:C}) no puede exceder el monto de la transacción original ({transaccion.MontoTransaccion:C}).");
            }

            var reembolsoYaExiste = await context.Reembolso.AnyAsync(r => r.IdTransaccion == reembolso.IdTransaccion);
            if (reembolsoYaExiste)
            {
                return Conflict("Ya existe una solicitud de reembolso para esta transacción.");
            }

            reembolso.Id = Guid.NewGuid();
            reembolso.FechaReembolso = DateTime.Now;
            reembolso.EstadoReembolso = "pendiente";

            context.Reembolso.Add(reembolso);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetReembolso", new { id = reembolso.Id }, reembolso);
        }

        // PUT: api/Reembolso/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReembolso(Guid id, [FromBody] Reembolso reembolso)
        {
            if (id != reembolso.Id)
            {
                return BadRequest("El ID del reembolso no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var reembolsoToUpdate = await context.Reembolso.FindAsync(id);
            if (reembolsoToUpdate == null)
            {
                return NotFound("No se encontro el reembolso.");
            }

            if (reembolsoToUpdate.EstadoReembolso != "pendiente")
            {
                return BadRequest("No se puede actualizar un reembolso que ya está procesado.");
            }

            if (reembolso.IdTransaccion != reembolsoToUpdate.IdTransaccion)
            {
                return BadRequest("No se permite cambiar la transacción asociada a un reembolso.");
            }

            reembolsoToUpdate.EstadoReembolso = reembolso.EstadoReembolso.ToLower();

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Reembolso.AnyAsync(e => e.Id == id))
                {
                    return NotFound("No se encontro el reembolso para actualizar.");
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
