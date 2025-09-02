using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
    public class PasajeroViajeController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public PasajeroViajeController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/PasajeroViaje
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PasajeroViaje>>> GetPasajerosViaje()
        {
            // Devuelve todas las asignaciones de pasajero-viaje.
            return Ok(await context.PasajeroViaje.ToListAsync());
        }

        // GET: api/PasajeroViaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("{id}")]
        public async Task<ActionResult<PasajeroViaje>> GetPasajeroViaje(Guid id)
        {
            var pasajeroViaje = await context.PasajeroViaje.FindAsync(id);

            if (pasajeroViaje == null)
            {
                return NotFound("Pasajero en el viaje no encontrado.");
            }

            return Ok(pasajeroViaje);
        }

        // GET: api/PasajeroViaje/viaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("viaje/{idViaje}")]
        public async Task<ActionResult<IEnumerable<PasajeroViaje>>> GetPasajerosPorViaje(Guid idViaje)
        {
            var pasajeros = await context.PasajeroViaje
                                         .Where(p => p.IdViaje == idViaje)
                                         .ToListAsync();

            if (!pasajeros.Any())
            {
                return NotFound($"No se encontraron pasajeros para el viaje con ID '{idViaje}'.");
            }

            return Ok(pasajeros);
        }

        // GET: api/PasajeroViaje/usuario/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("usuario/{idUsuario}")]
        public async Task<ActionResult<IEnumerable<PasajeroViaje>>> GetViajesPorUsuario(Guid idUsuario)
        {
            var viajes = await context.PasajeroViaje
                                      .Where(p => p.IdUsuario == idUsuario)
                                      .ToListAsync();

            if (!viajes.Any())
            {
                return NotFound($"El usuario con ID '{idUsuario}' no está registrado como pasajero en ningún viaje.");
            }

            return Ok(viajes);
        }
        // GET: api/PasajeroViaje/rutaspopulares
        [HttpGet("rutaspopulares")]
        public async Task<ActionResult<IEnumerable<object>>> GetRutasPopularesPorPasajeros()
        {
            var rutasPopulares = await context.PasajeroViaje
                .Join(context.Viaje, // Se une con la tabla Viaje
                      pasajero => pasajero.IdViaje,
                      viaje => viaje.Id,
                      (pasajero, viaje) => new { pasajero, viaje })
                .GroupBy(x => x.viaje.IdRuta) // Se agrupa por el ID de la ruta del viaje
                .Select(g => new {
                    IdRuta = g.Key,
                    TotalPasajeros = g.Count() // Se cuenta el total de pasajeros por ruta
                })
                .OrderByDescending(x => x.TotalPasajeros) // Se ordena de mayor a menor
                .Take(4) // Se seleccionan las 4 rutas más populares
                .ToListAsync();

            if (!rutasPopulares.Any())
            {
                return NotFound("No se encontraron rutas populares. No hay registros de pasajeros.");
            }

            return Ok(rutasPopulares);
        }
        // POST: api/PasajeroViaje
        [HttpPost]
        public async Task<ActionResult<PasajeroViaje>> PostPasajeroViaje([FromBody] PasajeroViajeDto pasajeroViajeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validar la existencia de las entidades relacionadas
            var viaje = await context.Viaje.FirstOrDefaultAsync(v => v.Id == pasajeroViajeDto.IdViaje);
            if (viaje == null)
            {
                return BadRequest($"El viaje con ID '{pasajeroViajeDto.IdViaje}' no existe.");
            }

            var usuarioExiste = await context.Usuario.AnyAsync(u => u.Id == pasajeroViajeDto.IdUsuario);
            if (!usuarioExiste)
            {
                return BadRequest($"El usuario con ID '{pasajeroViajeDto.IdUsuario}' no existe.");
            }

            if (pasajeroViajeDto.IdTipoPasajero.HasValue)
            {
                var tipoPasajeroExiste = await context.TipoPasajero.AnyAsync(tp => tp.Id == pasajeroViajeDto.IdTipoPasajero.Value);
                if (!tipoPasajeroExiste)
                {
                    return BadRequest($"El tipo de pasajero con ID '{pasajeroViajeDto.IdTipoPasajero.Value}' no existe.");
                }
            }

            // La propiedad IdParadaAbordaje es 'int' y requerida, por lo que no necesita HasValue.
            var paradaAbordajeExiste = await context.Parada.AnyAsync(p => p.Id == pasajeroViajeDto.IdParadaAbordaje);
            if (!paradaAbordajeExiste)
            {
                return BadRequest($"La parada de abordaje con ID '{pasajeroViajeDto.IdParadaAbordaje}' no existe.");
            }

            if (pasajeroViajeDto.IdPuntoDescenso.HasValue)
            {
                var puntoDescensoExiste = await context.Parada.AnyAsync(p => p.Id == pasajeroViajeDto.IdPuntoDescenso.Value);
                if (!puntoDescensoExiste)
                {
                    return BadRequest($"La parada de descenso con ID '{pasajeroViajeDto.IdPuntoDescenso.Value}' no existe.");
                }
            }

            // Validar que el viaje esté en un estado que permita la adición de pasajeros
            if (viaje.EstadoViaje != "programado" && viaje.EstadoViaje != "en_curso")
            {
                return BadRequest($"No se pueden registrar pasajeros en un viaje con estado '{viaje.EstadoViaje}'. Solo se permiten en viajes 'programado' o 'en_curso'.");
            }

            // Validar unicidad de la relación para evitar duplicados
            var pasajeroYaRegistrado = await context.PasajeroViaje.AnyAsync(pv =>
                pv.IdViaje == pasajeroViajeDto.IdViaje &&
                pv.IdUsuario == pasajeroViajeDto.IdUsuario);

            if (pasajeroYaRegistrado)
            {
                return BadRequest("El usuario ya está registrado como pasajero en este viaje.");
            }

            var pasajeroViaje = new PasajeroViaje
            {
                Id = Guid.NewGuid(),
                IdViaje = pasajeroViajeDto.IdViaje,
                IdUsuario = pasajeroViajeDto.IdUsuario,
                IdTipoPasajero = pasajeroViajeDto.IdTipoPasajero,
                IdParadaAbordaje = pasajeroViajeDto.IdParadaAbordaje,
                IdPuntoDescenso = pasajeroViajeDto.IdPuntoDescenso,
                FechaAbordaje = pasajeroViajeDto.FechaAbordaje,
                FechaDesenco = pasajeroViajeDto.FechaDesenco
            };

            context.PasajeroViaje.Add(pasajeroViaje);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetPasajeroViaje", new { id = pasajeroViaje.Id }, pasajeroViaje);
        }

        // PUT: api/PasajeroViaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPasajeroViaje(Guid id, [FromBody] PasajeroViajeDto pasajeroViajeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var pasajeroToUpdate = await context.PasajeroViaje.FindAsync(id);
            if (pasajeroToUpdate == null)
            {
                return NotFound("Pasajero en el viaje no encontrado.");
            }

            // Validar la existencia de las entidades relacionadas si se cambian
            if (pasajeroToUpdate.IdTipoPasajero != pasajeroViajeDto.IdTipoPasajero && pasajeroViajeDto.IdTipoPasajero.HasValue)
            {
                var tipoPasajeroExiste = await context.TipoPasajero.AnyAsync(tp => tp.Id == pasajeroViajeDto.IdTipoPasajero.Value);
                if (!tipoPasajeroExiste)
                {
                    return BadRequest($"El tipo de pasajero con ID '{pasajeroViajeDto.IdTipoPasajero.Value}' no existe.");
                }
            }

            // La propiedad IdParadaAbordaje es 'int' y requerida, por lo que no necesita HasValue.
            if (pasajeroToUpdate.IdParadaAbordaje != pasajeroViajeDto.IdParadaAbordaje)
            {
                var paradaAbordajeExiste = await context.Parada.AnyAsync(p => p.Id == pasajeroViajeDto.IdParadaAbordaje);
                if (!paradaAbordajeExiste)
                {
                    return BadRequest($"La parada de abordaje con ID '{pasajeroViajeDto.IdParadaAbordaje}' no existe.");
                }
            }

            if (pasajeroToUpdate.IdPuntoDescenso != pasajeroViajeDto.IdPuntoDescenso && pasajeroViajeDto.IdPuntoDescenso.HasValue)
            {
                var puntoDescensoExiste = await context.Parada.AnyAsync(p => p.Id == pasajeroViajeDto.IdPuntoDescenso.Value);
                if (!puntoDescensoExiste)
                {
                    return BadRequest($"La parada de descenso con ID '{pasajeroViajeDto.IdPuntoDescenso.Value}' no existe.");
                }
            }

            // Actualizar campos mutables
            pasajeroToUpdate.IdTipoPasajero = pasajeroViajeDto.IdTipoPasajero;
            pasajeroToUpdate.IdParadaAbordaje = pasajeroViajeDto.IdParadaAbordaje;
            pasajeroToUpdate.IdPuntoDescenso = pasajeroViajeDto.IdPuntoDescenso;
            pasajeroToUpdate.FechaAbordaje = pasajeroViajeDto.FechaAbordaje;
            pasajeroToUpdate.FechaDesenco = pasajeroViajeDto.FechaDesenco;

            context.Entry(pasajeroToUpdate).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PasajeroViajeExists(id))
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

        private bool PasajeroViajeExists(Guid id)
        {
            return context.PasajeroViaje.Any(e => e.Id == id);
        }

        public class PasajeroViajeDto
        {
            [Required(ErrorMessage = "El ID del viaje es obligatorio.")]
            public Guid IdViaje { get; set; }

            [Required(ErrorMessage = "El ID del usuario es obligatorio.")]
            public Guid IdUsuario { get; set; }

            public int? IdTipoPasajero { get; set; }

            [Required(ErrorMessage = "La parada de abordaje es obligatoria.")]
            public int IdParadaAbordaje { get; set; }

            [Range(1, int.MaxValue, ErrorMessage = "El punto de descenso debe ser mayor a 0.")]
            public int? IdPuntoDescenso { get; set; }

            public DateTime? FechaAbordaje { get; set; }
            public DateTime? FechaDesenco { get; set; }
        }
    }
}
