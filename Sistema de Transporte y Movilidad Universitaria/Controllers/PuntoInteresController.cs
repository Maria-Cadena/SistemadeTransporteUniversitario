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
    public class PuntoInteresController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public PuntoInteresController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/PuntoInteres
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PuntoInteres>>> GetPuntosInteres()
        {
            return Ok(await context.PuntoInteres.ToListAsync());
        }

        // GET: api/PuntoInteres/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PuntoInteres>> GetPuntoInteres(int id)
        {
            var puntoInteres = await context.PuntoInteres.FindAsync(id);

            if (puntoInteres == null)
            {
                return NotFound("Punto de interés no encontrado.");
            }

            return Ok(puntoInteres);
        }

        // POST: api/PuntoInteres
        [HttpPost]
        public async Task<ActionResult<PuntoInteres>> PostPuntoInteres([FromBody] PuntoInteres puntoInteres)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (puntoInteres.IdCampus.HasValue)
            {
                var campusExiste = await context.Campus.AnyAsync(c => c.Id == puntoInteres.IdCampus.Value);
                if (!campusExiste)
                {
                    return BadRequest($"El campus con ID '{puntoInteres.IdCampus.Value}' no existe.");
                }
            }

            var nombreExiste = await context.PuntoInteres.AnyAsync(pi => pi.Nombre.ToLower() == puntoInteres.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe un punto de interés con el mismo nombre.");
            }

            context.PuntoInteres.Add(puntoInteres);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetPuntoInteres", new { id = puntoInteres.Id }, puntoInteres);
        }

        // PUT: api/PuntoInteres/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPuntoInteres(int id, [FromBody] PuntoInteres puntoInteres)
        {
            if (id != puntoInteres.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var puntoInteresToUpdate = await context.PuntoInteres.FindAsync(id);
            if (puntoInteresToUpdate == null)
            {
                return NotFound("Punto de interés no encontrado.");
            }

            if (puntoInteres.IdCampus.HasValue && puntoInteresToUpdate.IdCampus != puntoInteres.IdCampus)
            {
                var campusExiste = await context.Campus.AnyAsync(c => c.Id == puntoInteres.IdCampus.Value);
                if (!campusExiste)
                {
                    return BadRequest($"El campus con ID '{puntoInteres.IdCampus.Value}' no existe.");
                }
            }

            var nombreDuplicado = await context.PuntoInteres.AnyAsync(pi =>
                pi.Nombre.ToLower() == puntoInteres.Nombre.ToLower() && pi.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro punto de interés con el mismo nombre.");
            }

            context.Entry(puntoInteresToUpdate).CurrentValues.SetValues(puntoInteres);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.PuntoInteres.AnyAsync(e => e.Id == id))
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
