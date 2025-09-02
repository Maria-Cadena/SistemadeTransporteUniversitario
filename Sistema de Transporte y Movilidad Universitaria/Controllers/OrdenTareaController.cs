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
    public class OrdenTareaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public OrdenTareaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/OrdenTarea
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrdenTarea>>> GetOrdenTareas()
        {
            return Ok(await context.OrdenTarea.ToListAsync());
        }

        // GET: api/OrdenTarea/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrdenTarea>> GetOrdenTarea(long id)
        {
            var ordenTarea = await context.OrdenTarea.FindAsync(id);

            if (ordenTarea == null)
            {
                return NotFound("Asignación de tarea a orden no encontrada.");
            }

            return Ok(ordenTarea);
        }

        // GET: api/OrdenTarea/orden/1
        [HttpGet("orden/{idOrden}")]
        public async Task<ActionResult<IEnumerable<OrdenTarea>>> GetTareasPorOrden(long idOrden)
        {
            var tareas = await context.OrdenTarea
                                       .Where(ot => ot.IdOrden == idOrden)
                                       .ToListAsync();

            if (!tareas.Any())
            {
                return NotFound($"No se encontraron tareas para la orden de mantenimiento con ID '{idOrden}'.");
            }

            return Ok(tareas);
        }

        // POST: api/OrdenTarea
        [HttpPost]
        public async Task<ActionResult<OrdenTarea>> PostOrdenTarea([FromBody] OrdenTarea ordenTarea)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ordenExiste = await context.OrdenMantenimiento.AnyAsync(o => o.Id == ordenTarea.IdOrden);
            if (!ordenExiste)
            {
                return BadRequest($"La orden de mantenimiento con ID '{ordenTarea.IdOrden}' no existe.");
            }

            var tareaExiste = await context.TareaMantenimiento.AnyAsync(t => t.Id == ordenTarea.IdTarea);
            if (!tareaExiste)
            {
                return BadRequest($"La tarea de mantenimiento con ID '{ordenTarea.IdTarea}' no existe.");
            }

            var asignacionExiste = await context.OrdenTarea.AnyAsync(ot =>
                ot.IdOrden == ordenTarea.IdOrden && ot.IdTarea == ordenTarea.IdTarea);

            if (asignacionExiste)
            {
                return BadRequest("Esta tarea ya está asignada a esta orden de mantenimiento.");
            }

            context.OrdenTarea.Add(ordenTarea);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetOrdenTarea", new { id = ordenTarea.Id }, ordenTarea);
        }

        // PUT: api/OrdenTarea/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrdenTarea(long id, [FromBody] OrdenTarea ordenTarea)
        {
            if (id != ordenTarea.Id)
            {
                return BadRequest("El ID de la asignación no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var asignacionToUpdate = await context.OrdenTarea.FindAsync(id);
            if (asignacionToUpdate == null)
            {
                return NotFound("Asignación de tarea a orden no encontrada.");
            }

            if (asignacionToUpdate.IdOrden != ordenTarea.IdOrden)
            {
                var ordenExiste = await context.OrdenMantenimiento.AnyAsync(o => o.Id == ordenTarea.IdOrden);
                if (!ordenExiste)
                {
                    return BadRequest($"La orden de mantenimiento con ID '{ordenTarea.IdOrden}' no existe.");
                }
            }

            if (asignacionToUpdate.IdTarea != ordenTarea.IdTarea)
            {
                var tareaExiste = await context.TareaMantenimiento.AnyAsync(t => t.Id == ordenTarea.IdTarea);
                if (!tareaExiste)
                {
                    return BadRequest($"La tarea de mantenimiento con ID '{ordenTarea.IdTarea}' no existe.");
                }
            }

            var asignacionDuplicada = await context.OrdenTarea.AnyAsync(ot =>
                ot.IdOrden == ordenTarea.IdOrden &&
                ot.IdTarea == ordenTarea.IdTarea &&
                ot.Id != id);

            if (asignacionDuplicada)
            {
                return BadRequest("Esta asignación de tarea a orden ya existe.");
            }

            context.Entry(asignacionToUpdate).CurrentValues.SetValues(ordenTarea);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.OrdenTarea.AnyAsync(e => e.Id == id))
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
