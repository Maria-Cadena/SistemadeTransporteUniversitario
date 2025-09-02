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
    public class CargoAplicadoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CargoAplicadoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/CargoAplicado
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CargoAplicado>>> GetCargosAplicados()
        {
            return Ok(await context.CargoAplicado.ToListAsync());
        }

        // GET: api/CargoAplicado/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CargoAplicado>> GetCargoAplicado(long id)
        {
            var cargoAplicado = await context.CargoAplicado.FindAsync(id);

            if (cargoAplicado == null)
            {
                return NotFound("No se encontro el cargo aplicado.");
            }

            return Ok(cargoAplicado);
        }

        // GET: api/CargoAplicado/reserva/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("reserva/{idReserva}")]
        public async Task<ActionResult<IEnumerable<CargoAplicado>>> GetCargosPorReserva(Guid idReserva)
        {
            var cargos = await context.CargoAplicado
                                       .Where(ca => ca.IdReserva == idReserva)
                                       .ToListAsync();

            if (!cargos.Any())
            {
                return NotFound($"No se encontraron cargos aplicados para la reserva con ID '{idReserva}'.");
            }

            return Ok(cargos);
        }

        // POST: api/CargoAplicado
        [HttpPost]
        public async Task<ActionResult<CargoAplicado>> PostCargoAplicado([FromBody] CargoAplicado cargoAplicado)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var reservaExiste = await context.Reserva.AnyAsync(r => r.Id == cargoAplicado.IdReserva);
            if (!reservaExiste)
            {
                return BadRequest($"No se encontro la reserva con el ID '{cargoAplicado.IdReserva}'.");
            }

            var cargoAdicional = await context.CargoAdicional.FindAsync(cargoAplicado.IdCargo);
            if (cargoAdicional == null)
            {
                return BadRequest($"No se encontro el cargo adicional con el ID '{cargoAplicado.IdCargo}'.");
            }

            var cargoYaAplicado = await context.CargoAplicado.AnyAsync(ca => ca.IdReserva == cargoAplicado.IdReserva && ca.IdCargo == cargoAplicado.IdCargo);
            if (cargoYaAplicado)
            {
                return Conflict("El cargo de este tipo ya ha sido aplicado a esta reserva.");
            }

            if (cargoAplicado.MontoCargo != cargoAdicional.Monto)
            {
                return BadRequest($"El monto del cargo aplicado ({cargoAplicado.MontoCargo}) no coincide con el monto fijo del cargo adicional ({cargoAdicional.Monto}).");
            }

            context.CargoAplicado.Add(cargoAplicado);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCargoAplicado", new { id = cargoAplicado.Id }, cargoAplicado);
        }

        // PUT: api/CargoAplicado/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCargoAplicado(long id, [FromBody] CargoAplicado cargoAplicado)
        {
            if (id != cargoAplicado.Id)
            {
                return BadRequest("El ID del cargo aplicado no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cargoToUpdate = await context.CargoAplicado.FindAsync(id);
            if (cargoToUpdate == null)
            {
                return NotFound("No se encontro el cargo aplicado.");
            }

            // Las llaves foráneas no deben ser actualizadas.
            if (cargoToUpdate.IdReserva != cargoAplicado.IdReserva || cargoToUpdate.IdCargo != cargoAplicado.IdCargo)
            {
                return BadRequest("No se permite cambiar la reserva o el tipo de cargo de un cargo aplicado.");
            }

            context.Entry(cargoToUpdate).CurrentValues.SetValues(cargoAplicado);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.CargoAplicado.AnyAsync(e => e.Id == id))
                {
                    return NotFound("No se encontro el cargo aplicado para actualizar.");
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
