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
    public class CargoAdicionalController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CargoAdicionalController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/CargoAdicional
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CargoAdicional>>> GetCargosAdicionales()
        {
            return Ok(await context.CargoAdicional.ToListAsync());
        }

        // GET: api/CargoAdicional/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CargoAdicional>> GetCargoAdicional(long id)
        {
            var cargoAdicional = await context.CargoAdicional.FindAsync(id);

            if (cargoAdicional == null)
            {
                return NotFound("No se encontro el cargo adicional.");
            }

            return Ok(cargoAdicional);
        }

        // POST: api/CargoAdicional
        [HttpPost]
        public async Task<ActionResult<CargoAdicional>> PostCargoAdicional([FromBody] CargoAdicional cargoAdicional)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.CargoAdicional.AnyAsync(ca => ca.Nombre.ToLower() == cargoAdicional.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un cargo adicional con el mismo nombre.");
            }

            context.CargoAdicional.Add(cargoAdicional);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCargoAdicional", new { id = cargoAdicional.Id }, cargoAdicional);
        }

        // PUT: api/CargoAdicional/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCargoAdicional(long id, [FromBody] CargoAdicional cargoAdicional)
        {
            if (id != cargoAdicional.Id)
            {
                return BadRequest("El ID del cargo no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cargoToUpdate = await context.CargoAdicional.FindAsync(id);
            if (cargoToUpdate == null)
            {
                return NotFound("No se encontro el cargo adicional.");
            }

            var nombreDuplicado = await context.CargoAdicional.AnyAsync(ca =>
                ca.Nombre.ToLower() == cargoAdicional.Nombre.ToLower() && ca.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro cargo adicional con el mismo nombre.");
            }

            context.Entry(cargoToUpdate).CurrentValues.SetValues(cargoAdicional);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.CargoAdicional.AnyAsync(e => e.Id == id))
                {
                    return NotFound("No se encontro el cargo adicional para actualizar.");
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
