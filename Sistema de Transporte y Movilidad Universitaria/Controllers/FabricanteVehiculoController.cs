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
    public class FabricanteVehiculoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public FabricanteVehiculoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/FabricanteVehiculo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FabricanteVehiculo>>> GetFabricantesVehiculo()
        {
            return Ok(await context.FabricanteVehiculo.ToListAsync());
        }

        // GET: api/FabricanteVehiculo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FabricanteVehiculo>> GetFabricanteVehiculo(int id)
        {
            var fabricanteVehiculo = await context.FabricanteVehiculo.FindAsync(id);

            if (fabricanteVehiculo == null)
            {
                return NotFound("Fabricante de vehículo no encontrado.");
            }

            return Ok(fabricanteVehiculo);
        }

        // POST: api/FabricanteVehiculo
        [HttpPost]
        public async Task<ActionResult<FabricanteVehiculo>> PostFabricanteVehiculo([FromBody] FabricanteVehiculo fabricanteVehiculo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.FabricanteVehiculo.AnyAsync(fv => fv.Nombre.ToLower() == fabricanteVehiculo.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un fabricante de vehículo con el mismo nombre.");
            }

            context.FabricanteVehiculo.Add(fabricanteVehiculo);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetFabricanteVehiculo", new { id = fabricanteVehiculo.Id }, fabricanteVehiculo);
        }

        // PUT: api/FabricanteVehiculo/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFabricanteVehiculo(int id, [FromBody] FabricanteVehiculo fabricanteVehiculo)
        {
            if (id != fabricanteVehiculo.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var fabricanteToUpdate = await context.FabricanteVehiculo.FindAsync(id);
            if (fabricanteToUpdate == null)
            {
                return NotFound("Fabricante de vehículo no encontrado.");
            }

            var nombreDuplicado = await context.FabricanteVehiculo.AnyAsync(fv =>
                fv.Nombre.ToLower() == fabricanteVehiculo.Nombre.ToLower() && fv.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro fabricante de vehículo con el mismo nombre.");
            }

            context.Entry(fabricanteToUpdate).CurrentValues.SetValues(fabricanteVehiculo);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.FabricanteVehiculo.AnyAsync(e => e.Id == id))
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
