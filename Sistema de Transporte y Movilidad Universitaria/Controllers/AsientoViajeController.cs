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
    public class AsientoViajeController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public AsientoViajeController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/AsientoViaje
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AsientoViaje>>> GetAsientosViaje()
        {
            return Ok(await context.AsientoViaje.ToListAsync());
        }

        // GET: api/AsientoViaje/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AsientoViaje>> GetAsientoViaje(long id)
        {
            var asientoViaje = await context.AsientoViaje.FindAsync(id);

            if (asientoViaje == null)
            {
                return NotFound("Asiento de viaje no encontrado.");
            }

            return Ok(asientoViaje);
        }

        // GET: api/AsientoViaje/viaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        // Opcional: api/AsientoViaje/viaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d?estado=disponible
        [HttpGet("viaje/{idViaje}")]
        public async Task<ActionResult<IEnumerable<AsientoViaje>>> GetAsientosPorViaje(Guid idViaje, [FromQuery] string? estado = null)
        {
            var asientos = context.AsientoViaje.Where(av => av.IdViaje == idViaje);

            if (!await asientos.AnyAsync())
            {
                return NotFound($"No se encontraron asientos para el viaje con ID '{idViaje}'.");
            }

            if (!string.IsNullOrEmpty(estado))
            {
                asientos = asientos.Where(av => av.Estado.ToLower() == estado.ToLower());
            }

            return Ok(await asientos.ToListAsync());
        }

        // POST: api/AsientoViaje
        [HttpPost]
        public async Task<ActionResult<AsientoViaje>> PostAsientoViaje([FromBody] AsientoViaje asientoViaje)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var viajeExiste = await context.Viaje.AnyAsync(v => v.Id == asientoViaje.IdViaje);
            if (!viajeExiste)
            {
                return BadRequest($"El viaje con ID '{asientoViaje.IdViaje}' no existe.");
            }

            var asientoYaExiste = await context.AsientoViaje.AnyAsync(av =>
                av.IdViaje == asientoViaje.IdViaje && av.NumeroAsiento == asientoViaje.NumeroAsiento);

            if (asientoYaExiste)
            {
                return BadRequest($"El asiento número {asientoViaje.NumeroAsiento} ya existe para este viaje.");
            }

            context.AsientoViaje.Add(asientoViaje);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetAsientoViaje", new { id = asientoViaje.Id }, asientoViaje);
        }

        // PUT: api/AsientoViaje/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsientoViaje(long id, [FromBody] AsientoViaje asientoViaje)
        {
            if (id != asientoViaje.Id)
            {
                return BadRequest("El ID del asiento no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var asientoToUpdate = await context.AsientoViaje.FindAsync(id);
            if (asientoToUpdate == null)
            {
                return NotFound("Asiento de viaje no encontrado.");
            }

            var viajeExiste = await context.Viaje.AnyAsync(v => v.Id == asientoViaje.IdViaje);
            if (!viajeExiste)
            {
                return BadRequest($"El viaje con ID '{asientoViaje.IdViaje}' no existe.");
            }

            var asientoDuplicado = await context.AsientoViaje.AnyAsync(av =>
                av.IdViaje == asientoViaje.IdViaje && av.NumeroAsiento == asientoViaje.NumeroAsiento && av.Id != id);

            if (asientoDuplicado)
            {
                return BadRequest($"El asiento número {asientoViaje.NumeroAsiento} ya existe para este viaje.");
            }

            context.Entry(asientoToUpdate).CurrentValues.SetValues(asientoViaje);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.AsientoViaje.AnyAsync(e => e.Id == id))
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
