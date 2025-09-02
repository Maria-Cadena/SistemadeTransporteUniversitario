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
    public class ReservaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ReservaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Reserva
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reserva>>> GetReservas()
        {
            return Ok(await context.Reserva.ToListAsync());
        }

        // GET: api/Reserva/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("{id}")]
        public async Task<ActionResult<Reserva>> GetReserva(Guid id)
        {
            var reserva = await context.Reserva.FindAsync(id);

            if (reserva == null)
            {
                return NotFound("Reserva no encontrada.");
            }

            return Ok(reserva);
        }
        // GET: api/Reserva/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("estado/{estado}")]
        public async Task<ActionResult<IEnumerable<Reserva>>> GetReservasPorEstado(string estado)
        {
            var estadoLower = estado.ToLower();
            if (estadoLower != "pendiente" && estadoLower != "confirmada" && estadoLower != "cancelada")
            {
                return BadRequest("Estado de reserva inválido. Los valores permitidos son 'pendiente', 'confirmada' o 'cancelada'.");
            }

            var reservas = await context.Reserva
                .Where(r => r.Estado.ToLower() == estadoLower)
                .Include(r => r.Usuario)
                .Include(r => r.AsientoViaje)
                .Include(r => r.PoliticaCancelacion)
                .ToListAsync();

            return Ok(reservas);
        }

        // GET: api/Reserva/usuario/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("usuario/{idUsuario}")]
        public async Task<ActionResult<IEnumerable<Reserva>>> GetReservasPorUsuario(Guid idUsuario)
        {
            var reservas = await context.Reserva
                                         .Where(r => r.IdUsuario == idUsuario)
                                         .ToListAsync();

            if (!reservas.Any())
            {
                return NotFound($"No se encontraron reservas para el usuario con ID '{idUsuario}'.");
            }

            return Ok(reservas);
        }

        // POST: api/Reserva
        [HttpPost]
        public async Task<ActionResult<Reserva>> PostReserva([FromBody] Reserva reserva)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == reserva.IdUsuario);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{reserva.IdUsuario}' no existe.");
            }

            var asientoViaje = await context.AsientoViaje.FindAsync(reserva.IdAsiento);
            if (asientoViaje == null)
            {
                return BadRequest($"El asiento con ID '{reserva.IdAsiento}' no existe.");
            }

            if (asientoViaje.Estado != "disponible")
            {
                return BadRequest($"El asiento no está disponible para reserva. Estado actual: '{asientoViaje.Estado}'.");
            }

            if (reserva.IdPoliticaCancelacion.HasValue)
            {
                var politicaExiste = await context.PoliticaCancelacion.AnyAsync(pc => pc.Id == reserva.IdPoliticaCancelacion.Value);
                if (!politicaExiste)
                {
                    return BadRequest($"La política de cancelación con ID '{reserva.IdPoliticaCancelacion.Value}' no existe.");
                }
            }

            var reservaYaExiste = await context.Reserva.AnyAsync(r => r.IdAsiento == reserva.IdAsiento);
            if (reservaYaExiste)
            {
                return BadRequest("El asiento ya ha sido reservado. No se puede crear una nueva reserva.");
            }

            var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                reserva.Id = Guid.NewGuid();
                reserva.FechaReserva = DateTime.UtcNow;
                reserva.Estado = "pendiente";

                context.Reserva.Add(reserva);

                asientoViaje.Estado = "reservado";
                context.Entry(asientoViaje).State = EntityState.Modified;

                await context.SaveChangesAsync();
                await transaction.CommitAsync();

                return CreatedAtAction("GetReserva", new { id = reserva.Id }, reserva);
            }
            catch
            {
                await transaction.RollbackAsync();
                return StatusCode(500, "Ocurrió un error al procesar la reserva. Inténtelo de nuevo.");
            }
        }

        // PUT: api/Reserva/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReserva(Guid id, [FromBody] Reserva reserva)
        {
            if (id != reserva.Id)
            {
                return BadRequest("El ID de la reserva no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var reservaToUpdate = await context.Reserva.FindAsync(id);
            if (reservaToUpdate == null)
            {
                return NotFound("Reserva no encontrada.");
            }

            var asientoViaje = await context.AsientoViaje.FindAsync(reservaToUpdate.IdAsiento);
            if (asientoViaje == null)
            {
                return StatusCode(500, "Error de consistencia de datos: El asiento asociado no existe.");
            }

            var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                if (reserva.Estado.ToLower() == "cancelada" && asientoViaje.Estado == "reservado")
                {
                    asientoViaje.Estado = "disponible";
                }

                context.Entry(asientoViaje).State = EntityState.Modified;
                context.Entry(reservaToUpdate).CurrentValues.SetValues(reserva);
                context.Entry(reservaToUpdate).State = EntityState.Modified;

                await context.SaveChangesAsync();
                await transaction.CommitAsync();

            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Reserva.AnyAsync(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch
            {
                await transaction.RollbackAsync();
                return StatusCode(500, "Ocurrió un error al actualizar la reserva. Inténtelo de nuevo.");
            }

            return NoContent();
        }

    }
}
