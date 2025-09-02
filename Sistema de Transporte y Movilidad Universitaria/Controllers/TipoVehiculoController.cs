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
    public class TipoVehiculoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoVehiculoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoVehiculo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoVehiculo>>> GetTiposVehiculo()
        {
            return Ok(await context.TipoVehiculo.ToListAsync());
        }

        // GET: api/TipoVehiculo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoVehiculo>> GetTipoVehiculo(int id)
        {
            var tipoVehiculo = await context.TipoVehiculo.FindAsync(id);

            if (tipoVehiculo == null)
            {
                return NotFound("Tipo de vehículo no encontrado.");
            }

            return Ok(tipoVehiculo);
        }

        // POST: api/TipoVehiculo
        [HttpPost]
        public async Task<ActionResult<TipoVehiculo>> PostTipoVehiculo([FromBody] TipoVehiculo tipoVehiculo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoVehiculo.AnyAsync(tv => tv.Nombre.ToLower() == tipoVehiculo.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un tipo de vehículo con el mismo nombre.");
            }

            context.TipoVehiculo.Add(tipoVehiculo);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoVehiculo", new { id = tipoVehiculo.Id }, tipoVehiculo);
        }

        // PUT: api/TipoVehiculo/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoVehiculo(int id, [FromBody] TipoVehiculo tipoVehiculo)
        {
            if (id != tipoVehiculo.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoVehiculoToUpdate = await context.TipoVehiculo.FindAsync(id);
            if (tipoVehiculoToUpdate == null)
            {
                return NotFound("Tipo de vehículo no encontrado.");
            }

            var nombreDuplicado = await context.TipoVehiculo.AnyAsync(tv =>
                tv.Nombre.ToLower() == tipoVehiculo.Nombre.ToLower() && tv.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro tipo de vehículo con el mismo nombre.");
            }

            context.Entry(tipoVehiculoToUpdate).CurrentValues.SetValues(tipoVehiculo);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.TipoVehiculo.AnyAsync(e => e.Id == id))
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
