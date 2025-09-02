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
    public class RepuestoOrdenController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RepuestoOrdenController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/RepuestoOrden
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RepuestoOrden>>> GetRepuestosOrden()
        {
            return Ok(await context.RepuestoOrden.ToListAsync());
        }

        // GET: api/RepuestoOrden/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RepuestoOrden>> GetRepuestoOrden(int id)
        {
            var repuestoOrden = await context.RepuestoOrden.FindAsync(id);

            if (repuestoOrden == null)
            {
                return NotFound("Repuesto de orden de mantenimiento no encontrado.");
            }

            return Ok(repuestoOrden);
        }

        // POST: api/RepuestoOrden
        [HttpPost]
        public async Task<ActionResult<RepuestoOrden>> PostRepuestoOrden([FromBody] RepuestoOrden repuestoOrden)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ordenExiste = await context.OrdenMantenimiento.AnyAsync(om => om.Id == repuestoOrden.IdOrden);
            if (!ordenExiste)
            {
                return BadRequest($"La orden de mantenimiento con ID '{repuestoOrden.IdOrden}' no existe.");
            }

            var repuestoExiste = await context.Repuesto.AnyAsync(r => r.Id == repuestoOrden.IdRepuesto);
            if (!repuestoExiste)
            {
                return BadRequest($"El repuesto con ID '{repuestoOrden.IdRepuesto}' no existe.");
            }

            var asignacionExiste = await context.RepuestoOrden.AnyAsync(ro =>
                ro.IdOrden == repuestoOrden.IdOrden && ro.IdRepuesto == repuestoOrden.IdRepuesto);

            if (asignacionExiste)
            {
                return BadRequest("Este repuesto ya está asignado a esta orden de mantenimiento.");
            }

            context.RepuestoOrden.Add(repuestoOrden);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRepuestoOrden", new { id = repuestoOrden.Id }, repuestoOrden);
        }

        // PUT: api/RepuestoOrden/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRepuestoOrden(int id, [FromBody] RepuestoOrden repuestoOrden)
        {
            if (id != repuestoOrden.Id)
            {
                return BadRequest("El ID de la asignación no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var asignacionToUpdate = await context.RepuestoOrden.FindAsync(id);
            if (asignacionToUpdate == null)
            {
                return NotFound("Repuesto de orden de mantenimiento no encontrado.");
            }

            if (asignacionToUpdate.IdOrden != repuestoOrden.IdOrden)
            {
                var ordenExiste = await context.OrdenMantenimiento.AnyAsync(om => om.Id == repuestoOrden.IdOrden);
                if (!ordenExiste)
                {
                    return BadRequest($"La orden de mantenimiento con ID '{repuestoOrden.IdOrden}' no existe.");
                }
            }

            if (asignacionToUpdate.IdRepuesto != repuestoOrden.IdRepuesto)
            {
                var repuestoExiste = await context.Repuesto.AnyAsync(r => r.Id == repuestoOrden.IdRepuesto);
                if (!repuestoExiste)
                {
                    return BadRequest($"El repuesto con ID '{repuestoOrden.IdRepuesto}' no existe.");
                }
            }

            var asignacionDuplicada = await context.RepuestoOrden.AnyAsync(ro =>
                ro.IdOrden == repuestoOrden.IdOrden &&
                ro.IdRepuesto == repuestoOrden.IdRepuesto &&
                ro.Id != id);

            if (asignacionDuplicada)
            {
                return BadRequest("Esta asignación de repuesto a orden ya existe.");
            }

            context.Entry(asignacionToUpdate).CurrentValues.SetValues(repuestoOrden);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.RepuestoOrden.AnyAsync(e => e.Id == id))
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
