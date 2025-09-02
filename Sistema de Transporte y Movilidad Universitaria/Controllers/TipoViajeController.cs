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
    public class TipoViajeController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext contex;

        public TipoViajeController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            contex = context;
        }

        // GET: api/TipoViaje
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoViaje>>> GetTiposViaje()
        {
            return Ok(await contex.TipoViaje.ToListAsync());
        }

        // GET: api/TipoViaje/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoViaje>> GetTipoViaje(int id)
        {
            var tipoViaje = await contex.TipoViaje.FindAsync(id);

            if (tipoViaje == null)
            {
                return NotFound("Tipo de viaje no encontrado.");
            }

            return Ok(tipoViaje);
        }

        // POST: api/TipoViaje
        [HttpPost]
        public async Task<ActionResult<TipoViaje>> PostTipoViaje([FromBody] TipoViaje tipoViaje)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await contex.TipoViaje.AnyAsync(tv => tv.Nombre.ToLower() == tipoViaje.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un tipo de viaje con el mismo nombre.");
            }

            contex.TipoViaje.Add(tipoViaje);
            await contex.SaveChangesAsync();

            return CreatedAtAction("GetTipoViaje", new { id = tipoViaje.Id }, tipoViaje);
        }

        // PUT: api/TipoViaje/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoViaje(int id, [FromBody] TipoViaje tipoViaje)
        {
            if (id != tipoViaje.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoViajeToUpdate = await contex.TipoViaje.FindAsync(id);
            if (tipoViajeToUpdate == null)
            {
                return NotFound("Tipo de viaje no encontrado.");
            }

            var nombreDuplicado = await contex.TipoViaje.AnyAsync(tv =>
                tv.Nombre.ToLower() == tipoViaje.Nombre.ToLower() && tv.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro tipo de viaje con el mismo nombre.");
            }

            contex.Entry(tipoViajeToUpdate).CurrentValues.SetValues(tipoViaje);

            try
            {
                await contex.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await contex.TipoViaje.AnyAsync(e => e.Id == id))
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
