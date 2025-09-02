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
    public class TransaccionPagoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TransaccionPagoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TransaccionPago
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransaccionPago>>> GetTransaccionesPago()
        {
            return Ok(await context.TransaccionPago.ToListAsync());
        }

        // GET: api/TransaccionPago/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("{id}")]
        public async Task<ActionResult<TransaccionPago>> GetTransaccionPago(Guid id)
        {
            var transaccion = await context.TransaccionPago.FindAsync(id);

            if (transaccion == null)
            {
                return NotFound("No se encontro la transacción de pago.");
            }

            return Ok(transaccion);
        }

        // GET: api/TransaccionPago/reserva/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("reserva/{idReserva}")]
        public async Task<ActionResult<TransaccionPago>> GetTransaccionPorReserva(Guid idReserva)
        {
            var transaccion = await context.TransaccionPago.FirstOrDefaultAsync(t => t.IdReserva == idReserva);

            if (transaccion == null)
            {
                return NotFound($"No se encontro una transacción para la reserva con ID '{idReserva}'.");
            }

            return Ok(transaccion);
        }

        // POST: api/TransaccionPago
        [HttpPost]
        public async Task<ActionResult<TransaccionPago>> PostTransaccionPago([FromBody] TransaccionPago transaccion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var reserva = await context.Reserva.FindAsync(transaccion.IdReserva);
            if (reserva == null)
            {
                return BadRequest($"No se encontro la reserva con el ID '{transaccion.IdReserva}'.");
            }

            if (reserva.Estado != "pendiente")
            {
                return BadRequest($"Solo se pueden crear transacciones para reservas en estado 'pendiente'.");
            }

            if (reserva.MontoTotal != transaccion.MontoTransaccion)
            {
                return BadRequest($"El monto de la transacción no coincide con el monto total de la reserva.");
            }

            var proveedorExiste = await context.ProveedorPago.AnyAsync(pp => pp.Id == transaccion.IdProveedorPago);
            if (!proveedorExiste)
            {
                return BadRequest($"No se encontro el proveedor de pago con el ID '{transaccion.IdProveedorPago}'.");
            }

            if (transaccion.IdMetodoPago.HasValue)
            {
                var metodoExiste = await context.MetodoPago.AnyAsync(mp => mp.Id == transaccion.IdMetodoPago.Value);
                if (!metodoExiste)
                {
                    return BadRequest($"No se encontro el método de pago con el ID '{transaccion.IdMetodoPago.Value}'.");
                }
            }

            var transaccionYaExiste = await context.TransaccionPago.AnyAsync(t => t.IdReserva == transaccion.IdReserva);
            if (transaccionYaExiste)
            {
                return Conflict("Ya existe una transacción de pago para esta reserva.");
            }

            transaccion.Id = Guid.NewGuid();
            transaccion.FechaTransaccion = DateTime.UtcNow;
            transaccion.EstadoTransaccion = "pendiente";

            context.TransaccionPago.Add(transaccion);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTransaccionPago", new { id = transaccion.Id }, transaccion);
        }

        // PUT: api/TransaccionPago/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTransaccionPago(Guid id, [FromBody] TransaccionPago transaccion)
        {
            if (id != transaccion.Id)
            {
                return BadRequest("El ID de la transacción no coincide con el ID de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var transaccionToUpdate = await context.TransaccionPago.FindAsync(id);
            if (transaccionToUpdate == null)
            {
                return NotFound("No se encontro la transacción de pago.");
            }

            if (transaccionToUpdate.EstadoTransaccion != "pendiente")
            {
                return BadRequest("No se puede actualizar una transacción que ya está procesada.");
            }

            var reserva = await context.Reserva.FindAsync(transaccionToUpdate.IdReserva);
            if (reserva == null)
            {
                return StatusCode(500, "Error de consistencia de datos: No se encontro la reserva asociada.");
            }

            var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                // Solo se permite actualizar el estado y los FKs.
                transaccionToUpdate.EstadoTransaccion = transaccion.EstadoTransaccion.ToLower();
                transaccionToUpdate.IdMetodoPago = transaccion.IdMetodoPago;
                transaccionToUpdate.IdProveedorPago = transaccion.IdProveedorPago;

                if (transaccionToUpdate.EstadoTransaccion == "completado")
                {
                    reserva.Estado = "confirmada";
                }
                else if (transaccionToUpdate.EstadoTransaccion == "fallido")
                {
                    reserva.Estado = "cancelada";
                }

                context.Entry(reserva).State = EntityState.Modified;
                context.Entry(transaccionToUpdate).State = EntityState.Modified;

                await context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.TransaccionPago.AnyAsync(e => e.Id == id))
                {
                    return NotFound("No se encontro la transacción de pago para actualizar.");
                }
                else
                {
                    throw;
                }
            }
            catch
            {
                await transaction.RollbackAsync();
                return StatusCode(500, "Ocurrió un error inesperado al actualizar la transacción.");
            }
            return NoContent();
        }

    }
}
