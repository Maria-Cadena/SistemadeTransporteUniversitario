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
    public class VehiculoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public VehiculoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Vehiculo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Vehiculo>>> GetVehiculos()
        {
            return Ok(await context.Vehiculo.ToListAsync());
        }

        // GET: api/Vehiculo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Vehiculo>> GetVehiculo(int id)
        {
            var vehiculo = await context.Vehiculo.FindAsync(id);

            if (vehiculo == null)
            {
                return NotFound("Vehículo no encontrado.");
            }

            return Ok(vehiculo);
        }

        // POST: api/Vehiculo
        [HttpPost]
        public async Task<ActionResult<Vehiculo>> PostVehiculo([FromBody] Vehiculo vehiculo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var modeloExiste = await context.ModeloVehiculo.AnyAsync(mv => mv.Id == vehiculo.IdModelo);
            if (!modeloExiste)
            {
                return BadRequest($"El modelo de vehículo con ID '{vehiculo.IdModelo}' no existe.");
            }

            if (vehiculo.IdTipoVehiculo.HasValue)
            {
                var tipoVehiculoExiste = await context.TipoVehiculo.AnyAsync(tv => tv.Id == vehiculo.IdTipoVehiculo.Value);
                if (!tipoVehiculoExiste)
                {
                    return BadRequest($"El tipo de vehículo con ID '{vehiculo.IdTipoVehiculo.Value}' no existe.");
                }
            }

            if (vehiculo.IdEmpresa.HasValue)
            {
                var empresaExiste = await context.EmpresaTransporte.AnyAsync(e => e.Id == vehiculo.IdEmpresa.Value);
                if (!empresaExiste)
                {
                    return BadRequest($"La empresa con ID '{vehiculo.IdEmpresa.Value}' no existe.");
                }
            }

            var placaExiste = await context.Vehiculo.AnyAsync(v => v.Placa.ToLower() == vehiculo.Placa.ToLower());
            if (placaExiste)
            {
                return BadRequest("Ya existe un vehículo con la misma placa.");
            }

            context.Vehiculo.Add(vehiculo);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetVehiculo", new { id = vehiculo.Id }, vehiculo);
        }

        // PUT: api/Vehiculo/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutVehiculo(int id, [FromBody] Vehiculo vehiculo)
        {
            if (id != vehiculo.Id)
            {
                return BadRequest("El ID del vehículo no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var vehiculoToUpdate = await context.Vehiculo.FindAsync(id);
            if (vehiculoToUpdate == null)
            {
                return NotFound("Vehículo no encontrado.");
            }

            if (vehiculoToUpdate.IdModelo != vehiculo.IdModelo)
            {
                var modeloExiste = await context.ModeloVehiculo.AnyAsync(mv => mv.Id == vehiculo.IdModelo);
                if (!modeloExiste)
                {
                    return BadRequest($"El modelo de vehículo con ID '{vehiculo.IdModelo}' no existe.");
                }
            }

            if (vehiculo.IdTipoVehiculo.HasValue && vehiculoToUpdate.IdTipoVehiculo != vehiculo.IdTipoVehiculo.Value)
            {
                var tipoVehiculoExiste = await context.TipoVehiculo.AnyAsync(tv => tv.Id == vehiculo.IdTipoVehiculo.Value);
                if (!tipoVehiculoExiste)
                {
                    return BadRequest($"El tipo de vehículo con ID '{vehiculo.IdTipoVehiculo.Value}' no existe.");
                }
            }

            if (vehiculo.IdEmpresa.HasValue && vehiculoToUpdate.IdEmpresa != vehiculo.IdEmpresa.Value)
            {
                var empresaExiste = await context.EmpresaTransporte.AnyAsync(e => e.Id == vehiculo.IdEmpresa.Value);
                if (!empresaExiste)
                {
                    return BadRequest($"La empresa con ID '{vehiculo.IdEmpresa.Value}' no existe.");
                }
            }

            var placaDuplicada = await context.Vehiculo.AnyAsync(v =>
                v.Placa.ToLower() == vehiculo.Placa.ToLower() &&
                v.Id != id);

            if (placaDuplicada)
            {
                return BadRequest("Ya existe otro vehículo con la misma placa.");
            }

            context.Entry(vehiculoToUpdate).CurrentValues.SetValues(vehiculo);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Vehiculo.AnyAsync(e => e.Id == id))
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
