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
    public class RequisitoViajeController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RequisitoViajeController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/RequisitoViaje
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RequisitoViaje>>> GetRequisitosViaje()
        {
            return Ok(await context.RequisitoViaje.ToListAsync());
        }

        // GET: api/RequisitoViaje/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RequisitoViaje>> GetRequisitoViaje(int id)
        {
            var requisitoViaje = await context.RequisitoViaje.FindAsync(id);

            if (requisitoViaje == null)
            {
                return NotFound("Requisito de viaje no encontrado.");
            }

            return Ok(requisitoViaje);
        }

        // POST: api/RequisitoViaje
        [HttpPost]
        public async Task<ActionResult<RequisitoViaje>> PostRequisitoViaje([FromBody] RequisitoViaje requisitoViaje)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var descripcionExiste = await context.RequisitoViaje.AnyAsync(rv => rv.Descripcion.ToLower() == requisitoViaje.Descripcion.ToLower());
            if (descripcionExiste)
            {
                return BadRequest("Ya existe un requisito de viaje con la misma descripción.");
            }

            context.RequisitoViaje.Add(requisitoViaje);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRequisitoViaje", new { id = requisitoViaje.Id }, requisitoViaje);
        }

        // PUT: api/RequisitoViaje/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRequisitoViaje(int id, [FromBody] RequisitoViaje requisitoViaje)
        {
            if (id != requisitoViaje.Id)
            {
                return BadRequest("El ID del requisito no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var requisitoToUpdate = await context.RequisitoViaje.FindAsync(id);
            if (requisitoToUpdate == null)
            {
                return NotFound("Requisito de viaje no encontrado.");
            }

            var descripcionDuplicada = await context.RequisitoViaje.AnyAsync(rv =>
                rv.Descripcion.ToLower() == requisitoViaje.Descripcion.ToLower() && rv.Id != id);

            if (descripcionDuplicada)
            {
                return BadRequest("Ya existe otro requisito de viaje con la misma descripción.");
            }

            context.Entry(requisitoToUpdate).CurrentValues.SetValues(requisitoViaje);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.RequisitoViaje.AnyAsync(e => e.Id == id))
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
