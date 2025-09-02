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
    public class EntrenamientoConductorController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public EntrenamientoConductorController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/EntrenamientoConductor
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EntrenamientoConductor>>> GetEntrenamientosConductor()
        {
            return Ok(await context.EntrenamientoConductor.ToListAsync());
        }

        // GET: api/EntrenamientoConductor/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EntrenamientoConductor>> GetEntrenamientoConductor(int id)
        {
            var entrenamiento = await context.EntrenamientoConductor.FindAsync(id);

            if (entrenamiento == null)
            {
                return NotFound("Entrenamiento no encontrado.");
            }

            return Ok(entrenamiento);
        }

        // POST: api/EntrenamientoConductor
        [HttpPost]
        public async Task<ActionResult<EntrenamientoConductor>> PostEntrenamientoConductor([FromBody] EntrenamientoConductor entrenamientoConductor)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.EntrenamientoConductor.AnyAsync(ec =>
                ec.Nombre.ToLower() == entrenamientoConductor.Nombre.ToLower());

            if (nombreExiste)
            {
                return BadRequest("Ya existe un entrenamiento con el mismo nombre.");
            }

            context.EntrenamientoConductor.Add(entrenamientoConductor);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetEntrenamientoConductor", new { id = entrenamientoConductor.Id }, entrenamientoConductor);
        }

        // PUT: api/EntrenamientoConductor/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEntrenamientoConductor(int id, [FromBody] EntrenamientoConductor entrenamientoConductor)
        {
            if (id != entrenamientoConductor.Id)
            {
                return BadRequest("El ID del entrenamiento no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var entrenamientoToUpdate = await context.EntrenamientoConductor.FindAsync(id);
            if (entrenamientoToUpdate == null)
            {
                return NotFound("Entrenamiento no encontrado.");
            }

            var nombreDuplicado = await context.EntrenamientoConductor.AnyAsync(ec =>
                ec.Nombre.ToLower() == entrenamientoConductor.Nombre.ToLower() && ec.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro entrenamiento con el mismo nombre.");
            }

            context.Entry(entrenamientoToUpdate).CurrentValues.SetValues(entrenamientoConductor);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.EntrenamientoConductor.AnyAsync(e => e.Id == id))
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
