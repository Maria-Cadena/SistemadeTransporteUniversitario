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
    public class RegistroFinancieroController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RegistroFinancieroController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RegistroFinanciero>>> GetRegistrosFinancieros()
        {
            return Ok(await context.RegistroFinanciero
                .Include(rf => rf.TipoTransaccion)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RegistroFinanciero>> GetRegistroFinanciero(long id)
        {
            var registroFinanciero = await context.RegistroFinanciero
                .Include(rf => rf.TipoTransaccion)
                .FirstOrDefaultAsync(rf => rf.Id == id);

            if (registroFinanciero == null)
            {
                return NotFound("Registro financiero no encontrado.");
            }

            return Ok(registroFinanciero);
        }

        [HttpPost]
        public async Task<ActionResult<RegistroFinanciero>> PostRegistroFinanciero([FromBody] RegistroFinanciero registroFinanciero)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (registroFinanciero.IdTransaccion.HasValue && !await context.TransaccionPago.AnyAsync(t => t.Id == registroFinanciero.IdTransaccion.Value))
            {
                return BadRequest($"La transaccion de pago con ID '{registroFinanciero.IdTransaccion.Value}' no existe.");
            }

            if (registroFinanciero.IdReserva.HasValue && !await context.Reserva.AnyAsync(r => r.Id == registroFinanciero.IdReserva.Value))
            {
                return BadRequest($"La reserva con ID '{registroFinanciero.IdReserva.Value}' no existe.");
            }

            if (registroFinanciero.IdCuentaContable.HasValue && !await context.CuentaContable.AnyAsync(cc => cc.Id == registroFinanciero.IdCuentaContable.Value))
            {
                return BadRequest($"La cuenta contable con ID '{registroFinanciero.IdCuentaContable.Value}' no existe.");
            }

            if (registroFinanciero.IdTipoTransaccion.HasValue && !await context.TipoTransaccion.AnyAsync(tt => tt.Id == registroFinanciero.IdTipoTransaccion.Value))
            {
                return BadRequest($"El tipo de transaccion con ID '{registroFinanciero.IdTipoTransaccion.Value}' no existe.");
            }

            context.RegistroFinanciero.Add(registroFinanciero);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRegistroFinanciero", new { id = registroFinanciero.Id }, registroFinanciero);
        }

        [HttpGet("transaccion/{idTransaccion}")]
        public async Task<ActionResult<IEnumerable<RegistroFinanciero>>> GetRegistrosPorTransaccion(Guid idTransaccion)
        {
            var registros = await context.RegistroFinanciero
                .Where(rf => rf.IdTransaccion == idTransaccion)
                .Include(rf => rf.TipoTransaccion)
                .ToListAsync();

            if (!registros.Any())
            {
                return NotFound($"No se encontraron registros financieros para la transaccion con ID '{idTransaccion}'.");
            }

            return Ok(registros);
        }

        [HttpGet("reserva/{idReserva}")]
        public async Task<ActionResult<IEnumerable<RegistroFinanciero>>> GetRegistrosPorReserva(Guid idReserva)
        {
            var registros = await context.RegistroFinanciero
                .Where(rf => rf.IdReserva == idReserva)
                .Include(rf => rf.TipoTransaccion)
                .ToListAsync();

            if (!registros.Any())
            {
                return NotFound($"No se encontraron registros financieros para la reserva con ID '{idReserva}'.");
            }

            return Ok(registros);
        }

        [HttpGet("cuenta/{idCuentaContable}")]
        public async Task<ActionResult<IEnumerable<RegistroFinanciero>>> GetRegistrosPorCuentaContable(int idCuentaContable)
        {
            var registros = await context.RegistroFinanciero
                .Where(rf => rf.IdCuentaContable == idCuentaContable)
                .Include(rf => rf.TipoTransaccion)
                .ToListAsync();

            if (!registros.Any())
            {
                return NotFound($"No se encontraron registros financieros para la cuenta contable con ID '{idCuentaContable}'.");
            }

            return Ok(registros);
        }

        [HttpGet("rango")]
        public async Task<ActionResult<IEnumerable<RegistroFinanciero>>> GetRegistrosPorRangoDeFecha([FromQuery] DateTime? inicio, [FromQuery] DateTime? fin)
        {
            if (!inicio.HasValue || !fin.HasValue)
            {
                return BadRequest("Debe especificar las fechas de inicio y fin para la consulta.");
            }

            var registros = await context.RegistroFinanciero
                .Where(rf => rf.Fecha.Date >= inicio.Value.Date && rf.Fecha.Date <= fin.Value.Date)
                .Include(rf => rf.TipoTransaccion)
                .ToListAsync();

            if (!registros.Any())
            {
                return NotFound("No se encontraron registros en el rango de fechas especificado.");
            }

            return Ok(registros);
        }
    }
    }

