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
    public class ManifiestoViajeController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ManifiestoViajeController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/ManifiestoViaje
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ManifiestoViaje>>> GetManifiestos()
        {
            return Ok(await context.ManifiestoViaje.ToListAsync());
        }

        // GET: api/ManifiestoViaje/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ManifiestoViaje>> GetManifiesto(long id)
        {
            var manifiesto = await context.ManifiestoViaje.FindAsync(id);

            if (manifiesto == null)
            {
                return NotFound("Manifiesto de viaje no encontrado.");
            }

            return Ok(manifiesto);
        }

        // GET: api/ManifiestoViaje/viaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("viaje/{idViaje}")]
        public async Task<ActionResult<ManifiestoViaje>> GetManifiestoPorViaje(Guid idViaje)
        {
            var manifiesto = await context.ManifiestoViaje
                                           .FirstOrDefaultAsync(m => m.IdViaje == idViaje);

            if (manifiesto == null)
            {
                return NotFound($"El manifiesto para el viaje con ID '{idViaje}' aún no ha sido generado.");
            }

            return Ok(manifiesto);
        }

        // POST: api/ManifiestoViaje/generar/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpPost("generar/{idViaje}")]
        public async Task<ActionResult<ManifiestoViaje>> GenerarManifiestoViaje(Guid idViaje)
        {
            var viaje = await context.Viaje.FindAsync(idViaje);
            if (viaje == null)
            {
                return NotFound($"El viaje con ID '{idViaje}' no existe.");
            }

            if (viaje.EstadoViaje != "finalizado")
            {
                return BadRequest($"El manifiesto solo se puede generar para viajes con estado 'finalizado'. El estado actual es '{viaje.EstadoViaje}'.");
            }

            var manifiestoExistente = await context.ManifiestoViaje.AnyAsync(m => m.IdViaje == idViaje);
            if (manifiestoExistente)
            {
                return Conflict($"El manifiesto para el viaje con ID '{idViaje}' ya ha sido generado.");
            }

            var totalPasajeros = await context.PasajeroViaje.CountAsync(pv => pv.IdViaje == idViaje);

            // Asumimos un precio fijo por pasajero para este ejemplo. En un sistema real, esto se obtendría de la configuración de la ruta.
            const decimal precioPorPasajero = 2.50M;
            var totalRecaudacion = totalPasajeros * precioPorPasajero;

            var nuevoManifiesto = new ManifiestoViaje
            {
                IdViaje = idViaje,
                TotalPasajeros = totalPasajeros,
                TotalRecaudacion = totalRecaudacion
            };

            context.ManifiestoViaje.Add(nuevoManifiesto);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetManifiesto", new { id = nuevoManifiesto.Id }, nuevoManifiesto);
        }

    }
}
