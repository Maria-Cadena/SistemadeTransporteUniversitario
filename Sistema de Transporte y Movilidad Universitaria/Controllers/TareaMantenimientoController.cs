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
    public class TareaMantenimientoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TareaMantenimientoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TareaMantenimiento
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TareaMantenimiento>>> GetTareasMantenimiento()
        {
            return Ok(await context.TareaMantenimiento.ToListAsync());
        }

        // GET: api/TareaMantenimiento/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TareaMantenimiento>> GetTareaMantenimiento(int id)
        {
            var tareaMantenimiento = await context.TareaMantenimiento.FindAsync(id);

            if (tareaMantenimiento == null)
            {
                return NotFound("Tarea de mantenimiento no encontrada.");
            }

            return Ok(tareaMantenimiento);
        }

        // POST: api/TareaMantenimiento
        [HttpPost]
        public async Task<ActionResult<TareaMantenimiento>> PostTareaMantenimiento([FromBody] TareaMantenimiento tareaMantenimiento)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TareaMantenimiento.AnyAsync(tm => tm.Nombre.ToLower() == tareaMantenimiento.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe una tarea de mantenimiento con el mismo nombre.");
            }

            context.TareaMantenimiento.Add(tareaMantenimiento);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTareaMantenimiento", new { id = tareaMantenimiento.Id }, tareaMantenimiento);
        }

        // PUT: api/TareaMantenimiento/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTareaMantenimiento(int id, [FromBody] TareaMantenimiento tareaMantenimiento)
        {
            if (id != tareaMantenimiento.Id)
            {
                return BadRequest("El ID de la tarea no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tareaToUpdate = await context.TareaMantenimiento.FindAsync(id);
            if (tareaToUpdate == null)
            {
                return NotFound("Tarea de mantenimiento no encontrada.");
            }

            var nombreDuplicado = await context.TareaMantenimiento.AnyAsync(tm =>
                tm.Nombre.ToLower() == tareaMantenimiento.Nombre.ToLower() && tm.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otra tarea de mantenimiento con el mismo nombre.");
            }

            context.Entry(tareaToUpdate).CurrentValues.SetValues(tareaMantenimiento);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.TareaMantenimiento.AnyAsync(e => e.Id == id))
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
