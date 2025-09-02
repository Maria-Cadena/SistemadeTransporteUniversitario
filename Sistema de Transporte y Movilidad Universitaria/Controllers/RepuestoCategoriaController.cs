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
    public class RepuestoCategoriaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RepuestoCategoriaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/RepuestoCategoria
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RepuestoCategoria>>> GetRepuestosCategorias()
        {
            return Ok(await context.RepuestoCategoria.ToListAsync());
        }

        // GET: api/RepuestoCategoria/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RepuestoCategoria>> GetRepuestoCategoria(int id)
        {
            var repuestoCategoria = await context.RepuestoCategoria.FindAsync(id);

            if (repuestoCategoria == null)
            {
                return NotFound("Asignación de repuesto a categoría no encontrada.");
            }

            return Ok(repuestoCategoria);
        }

        // POST: api/RepuestoCategoria
        [HttpPost]
        public async Task<ActionResult<RepuestoCategoria>> PostRepuestoCategoria([FromBody] RepuestoCategoria repuestoCategoria)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var repuestoExiste = await context.Repuesto.AnyAsync(r => r.Id == repuestoCategoria.IdRepuesto);
            if (!repuestoExiste)
            {
                return BadRequest($"El repuesto con ID '{repuestoCategoria.IdRepuesto}' no existe.");
            }

            var categoriaExiste = await context.CategoriaRepuesto.AnyAsync(cr => cr.Id == repuestoCategoria.IdCategoria);
            if (!categoriaExiste)
            {
                return BadRequest($"La categoría con ID '{repuestoCategoria.IdCategoria}' no existe.");
            }

            var asignacionExiste = await context.RepuestoCategoria.AnyAsync(rc =>
                rc.IdRepuesto == repuestoCategoria.IdRepuesto && rc.IdCategoria == repuestoCategoria.IdCategoria);
            if (asignacionExiste)
            {
                return BadRequest("Este repuesto ya está asignado a esta categoría.");
            }

            context.RepuestoCategoria.Add(repuestoCategoria);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRepuestoCategoria", new { id = repuestoCategoria.Id }, repuestoCategoria);
        }

        // PUT: api/RepuestoCategoria/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRepuestoCategoria(int id, [FromBody] RepuestoCategoria repuestoCategoria)
        {
            if (id != repuestoCategoria.Id)
            {
                return BadRequest("El ID de la asignación no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var asignacionToUpdate = await context.RepuestoCategoria.FindAsync(id);
            if (asignacionToUpdate == null)
            {
                return NotFound("Asignación de repuesto a categoría no encontrada.");
            }

            if (asignacionToUpdate.IdRepuesto != repuestoCategoria.IdRepuesto)
            {
                var repuestoExiste = await context.Repuesto.AnyAsync(r => r.Id == repuestoCategoria.IdRepuesto);
                if (!repuestoExiste)
                {
                    return BadRequest($"El repuesto con ID '{repuestoCategoria.IdRepuesto}' no existe.");
                }
            }

            if (asignacionToUpdate.IdCategoria != repuestoCategoria.IdCategoria)
            {
                var categoriaExiste = await context.CategoriaRepuesto.AnyAsync(cr => cr.Id == repuestoCategoria.IdCategoria);
                if (!categoriaExiste)
                {
                    return BadRequest($"La categoría con ID '{repuestoCategoria.IdCategoria}' no existe.");
                }
            }

            var asignacionDuplicada = await context.RepuestoCategoria.AnyAsync(rc =>
                rc.IdRepuesto == repuestoCategoria.IdRepuesto &&
                rc.IdCategoria == repuestoCategoria.IdCategoria &&
                rc.Id != id);

            if (asignacionDuplicada)
            {
                return BadRequest("Esta asignación de repuesto a categoría ya existe.");
            }

            context.Entry(asignacionToUpdate).CurrentValues.SetValues(repuestoCategoria);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.RepuestoCategoria.AnyAsync(e => e.Id == id))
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
