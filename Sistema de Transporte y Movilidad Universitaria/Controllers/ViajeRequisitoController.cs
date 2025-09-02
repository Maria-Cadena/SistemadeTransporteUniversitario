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
    public class ViajeRequisitoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ViajeRequisitoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }


        // GET: api/ViajeRequisito
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ViajeRequisito>>> GetViajesRequisitos()
        {
            return Ok(await context.ViajeRequisito.ToListAsync());
        }

        // GET: api/ViajeRequisito/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ViajeRequisito>> GetViajeRequisito(int id)
        {
            var viajeRequisito = await context.ViajeRequisito.FindAsync(id);

            if (viajeRequisito == null)
            {
                return NotFound("Requisito de viaje no encontrado.");
            }

            return Ok(viajeRequisito);
        }

        // GET: api/ViajeRequisito/viaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("viaje/{idViaje}")]
        public async Task<ActionResult<IEnumerable<ViajeRequisito>>> GetRequisitosPorViaje(Guid idViaje)
        {
            var requisitos = await context.ViajeRequisito
                                           .Where(vr => vr.IdViaje == idViaje)
                                           .ToListAsync();

            if (!requisitos.Any())
            {
                return NotFound($"No se encontraron requisitos para el viaje con ID '{idViaje}'.");
            }

            return Ok(requisitos);
        }

        // GET: api/ViajeRequisito/requisito/1
        [HttpGet("requisito/{idRequisito}")]
        public async Task<ActionResult<IEnumerable<ViajeRequisito>>> GetViajesPorRequisito(int idRequisito)
        {
            var viajes = await context.ViajeRequisito
                                       .Where(vr => vr.IdRequisito == idRequisito)
                                       .ToListAsync();

            if (!viajes.Any())
            {
                return NotFound($"No se encontraron viajes con el requisito con ID '{idRequisito}'.");
            }

            return Ok(viajes);
        }

        // POST: api/ViajeRequisito
        [HttpPost]
        public async Task<ActionResult<ViajeRequisito>> PostViajeRequisito([FromBody] ViajeRequisito viajeRequisito)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var viajeExiste = await context.Viaje.AnyAsync(v => v.Id == viajeRequisito.IdViaje);
            if (!viajeExiste)
            {
                return BadRequest($"El viaje con ID '{viajeRequisito.IdViaje}' no existe.");
            }

            var requisitoExiste = await context.RequisitoViaje.AnyAsync(r => r.Id == viajeRequisito.IdRequisito);
            if (!requisitoExiste)
            {
                return BadRequest($"El requisito con ID '{viajeRequisito.IdRequisito}' no existe.");
            }

            var viajeRequisitoYaExiste = await context.ViajeRequisito.AnyAsync(vr =>
                vr.IdViaje == viajeRequisito.IdViaje && vr.IdRequisito == viajeRequisito.IdRequisito);

            if (viajeRequisitoYaExiste)
            {
                return BadRequest("El requisito ya está asignado a este viaje.");
            }

            context.ViajeRequisito.Add(viajeRequisito);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetViajeRequisito", new { id = viajeRequisito.Id }, viajeRequisito);
        }

        // PUT: api/ViajeRequisito/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutViajeRequisito(int id, [FromBody] ViajeRequisito viajeRequisito)
        {
            if (id != viajeRequisito.Id)
            {
                return BadRequest("El ID del requisito de viaje no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var requisitoToUpdate = await context.ViajeRequisito.FindAsync(id);
            if (requisitoToUpdate == null)
            {
                return NotFound("Requisito de viaje no encontrado.");
            }

            requisitoToUpdate.EstadoCumplimiento = viajeRequisito.EstadoCumplimiento;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.ViajeRequisito.AnyAsync(e => e.Id == id))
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
