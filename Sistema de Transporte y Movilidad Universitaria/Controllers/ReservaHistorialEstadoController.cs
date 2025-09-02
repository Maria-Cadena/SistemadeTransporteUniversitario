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
    public class ReservaHistorialEstadoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ReservaHistorialEstadoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/ReservaHistorialEstado
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReservaHistorialEstado>>> GetHistorialEstados()
        {
            return Ok(await context.ReservaHistorialEstado.ToListAsync());
        }

        // GET: api/ReservaHistorialEstado/5
        [HttpGet("{idHistorial}")]
        public async Task<ActionResult<ReservaHistorialEstado>> GetHistorialEstado(long idHistorial)
        {
            var historial = await context.ReservaHistorialEstado.FindAsync(idHistorial);

            if (historial == null)
            {
                return NotFound("No se encontro el registro de historial.");
            }

            return Ok(historial);
        }

        // GET: api/ReservaHistorialEstado/reserva/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("reserva/{idReserva}")]
        public async Task<ActionResult<IEnumerable<ReservaHistorialEstado>>> GetHistorialPorReserva(Guid idReserva)
        {
            var historial = await context.ReservaHistorialEstado
                                          .Where(h => h.IdReserva == idReserva)
                                          .OrderBy(h => h.FechaCambio)
                                          .ToListAsync();

            if (!historial.Any())
            {
                return NotFound($"No se encontro historial de estado para la reserva con ID '{idReserva}'.");
            }

            return Ok(historial);
        }

        // POST: api/ReservaHistorialEstado
        [HttpPost]
        public async Task<ActionResult<ReservaHistorialEstado>> PostHistorialEstado([FromBody] ReservaHistorialEstado historial)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var reservaExiste = await context.Reserva.AnyAsync(r => r.Id == historial.IdReserva);
            if (!reservaExiste)
            {
                return BadRequest($"No se encontro la reserva con el ID '{historial.IdReserva}'.");
            }

            historial.FechaCambio = DateTime.Now;

            context.ReservaHistorialEstado.Add(historial);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetHistorialEstado", new { idHistorial = historial.IdHistorial }, historial);
        }
    }
}
