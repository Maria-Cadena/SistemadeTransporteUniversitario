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
    public class ViajeReservadoHistorialController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ViajeReservadoHistorialController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/ViajeReservadoHistorial
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ViajeReservadoHistorial>>> GetViajesReservados()
        {
            return Ok(await context.ViajeReservadoHistorial.ToListAsync());
        }

        // GET: api/ViajeReservadoHistorial/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ViajeReservadoHistorial>> GetViajeReservado(long id)
        {
            var reserva = await context.ViajeReservadoHistorial.FindAsync(id);

            if (reserva == null)
            {
                return NotFound("Reserva no encontrada.");
            }

            return Ok(reserva);
        }

        // GET: api/ViajeReservadoHistorial/usuario/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("usuario/{idUsuario}")]
        public async Task<ActionResult<IEnumerable<ViajeReservadoHistorial>>> GetReservasPorUsuario(Guid idUsuario)
        {
            var reservas = await context.ViajeReservadoHistorial
                                         .Where(r => r.IdUsuario == idUsuario)
                                         .OrderByDescending(r => r.FechaReserva)
                                         .ToListAsync();

            if (!reservas.Any())
            {
                return NotFound($"No se encontraron reservas para el usuario con ID '{idUsuario}'.");
            }

            return Ok(reservas);
        }

        // GET: api/ViajeReservadoHistorial/viaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("viaje/{idViaje}")]
        public async Task<ActionResult<IEnumerable<ViajeReservadoHistorial>>> GetReservasPorViaje(Guid idViaje)
        {
            var reservas = await context.ViajeReservadoHistorial
                                         .Where(r => r.IdViaje == idViaje)
                                         .ToListAsync();

            if (!reservas.Any())
            {
                return NotFound($"No se encontraron reservas para el viaje con ID '{idViaje}'.");
            }

            return Ok(reservas);
        }

        // POST: api/ViajeReservadoHistorial
        [HttpPost]
        public async Task<ActionResult<ViajeReservadoHistorial>> PostViajeReservado([FromBody] ViajeReservadoHistorial reserva)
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

            var viaje = await context.Viaje.FindAsync(reserva.IdViaje);
            if (viaje == null)
            {
                return BadRequest($"El viaje con ID '{reserva.IdViaje}' no existe.");
            }

            if (viaje.EstadoViaje != "programado")
            {
                return BadRequest($"No se pueden realizar reservas para un viaje con estado '{viaje.EstadoViaje}'. Solo se aceptan reservas para viajes 'programado'.");
            }

            var reservaExistente = await context.ViajeReservadoHistorial.AnyAsync(r =>
                r.IdUsuario == reserva.IdUsuario && r.IdViaje == reserva.IdViaje);

            if (reservaExistente)
            {
                return BadRequest("Ya existe una reserva para este usuario en este viaje.");
            }

            var asientosDisponibles = await context.AsientoViaje.CountAsync(a =>
                a.IdViaje == reserva.IdViaje && a.Estado == "disponible");

            if (asientosDisponibles == 0)
            {
                return BadRequest("No hay asientos disponibles para este viaje.");
            }

            reserva.FechaReserva = DateTime.UtcNow;
            reserva.EstadoReserva = "confirmada";

            context.ViajeReservadoHistorial.Add(reserva);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetViajeReservado", new { id = reserva.Id }, reserva);
        }

        // PUT: api/ViajeReservadoHistorial/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutViajeReservado(long id, [FromBody] ViajeReservadoHistorial reserva)
        {
            if (id != reserva.Id)
            {
                return BadRequest("El ID de la reserva no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var reservaToUpdate = await context.ViajeReservadoHistorial.FindAsync(id);
            if (reservaToUpdate == null)
            {
                return NotFound("Reserva no encontrada.");
            }

            reservaToUpdate.EstadoReserva = reserva.EstadoReserva;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.ViajeReservadoHistorial.AnyAsync(e => e.Id == id))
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
