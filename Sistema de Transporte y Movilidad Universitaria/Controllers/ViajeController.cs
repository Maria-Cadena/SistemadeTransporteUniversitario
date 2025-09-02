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
    public class ViajeController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ViajeController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Viaje
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Viaje>>> GetViajes()
        {
            return Ok(await context.Viaje.ToListAsync());
        }

        // GET: api/Viaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("{id}")]
        public async Task<ActionResult<Viaje>> GetViaje(Guid id)
        {
            var viaje = await context.Viaje.FindAsync(id);

            if (viaje == null)
            {
                return NotFound("Viaje no encontrado.");
            }

            return Ok(viaje);
        }

        // GET: api/Viaje/vehiculo/1
        [HttpGet("vehiculo/{idVehiculo}")]
        public async Task<ActionResult<IEnumerable<Viaje>>> GetViajesPorVehiculo(int idVehiculo)
        {
            var viajes = await context.Viaje
                                       .Where(v => v.IdVehiculo == idVehiculo)
                                       .ToListAsync();

            if (!viajes.Any())
            {
                return NotFound($"No se encontraron viajes para el vehículo con ID '{idVehiculo}'.");
            }

            return Ok(viajes);
        }

        // GET: api/Viaje/conductor/1
        [HttpGet("conductor/{idConductor}")]
        public async Task<ActionResult<IEnumerable<Viaje>>> GetViajesPorConductor(long idConductor)
        {
            var viajes = await context.Viaje
                                       .Where(v => v.IdConductor == idConductor)
                                       .ToListAsync();

            if (!viajes.Any())
            {
                return NotFound($"No se encontraron viajes para el conductor con ID '{idConductor}'.");
            }

            return Ok(viajes);
        }

        // GET: api/Viaje/ruta/1
        [HttpGet("ruta/{idRuta}")]
        public async Task<ActionResult<IEnumerable<Viaje>>> GetViajesPorRuta(int idRuta)
        {
            var viajes = await context.Viaje
                                       .Where(v => v.IdRuta == idRuta)
                                       .ToListAsync();

            if (!viajes.Any())
            {
                return NotFound($"No se encontraron viajes para la ruta con ID '{idRuta}'.");
            }

            return Ok(viajes);
        }

        // GET: api/Viaje/fecha/2025-08-26
        [HttpGet("fecha/{fechaViaje}")]
        public async Task<ActionResult<IEnumerable<Viaje>>> GetViajesPorFecha(DateTime fechaViaje)
        {
            var viajes = await context.Viaje
                                       .Where(v => v.FechaViaje.Date == fechaViaje.Date)
                                       .ToListAsync();

            if (!viajes.Any())
            {
                return NotFound($"No se encontraron viajes para la fecha '{fechaViaje.ToShortDateString()}'.");
            }

            return Ok(viajes);
        }
        // GET: api/Viaje/puntualidad
        [HttpGet("puntualidad")]
        public async Task<ActionResult<double>> GetPorcentajePuntualidad()
        {
            // Obtener todos los viajes que han finalizado o están en curso y tienen una hora de salida real.
            var viajesConSalidaReal = await context.Viaje
                .Where(v => v.HoraSalidaReal.HasValue && (v.EstadoViaje == "en_curso" || v.EstadoViaje == "finalizado"))
                .ToListAsync();

            if (!viajesConSalidaReal.Any())
            {
                return Ok(0.0); // Devuelve 0% si no hay viajes con salida real
            }

            // Definir un umbral de tolerancia para el retraso (5 minutos).
            var umbralRetraso = TimeSpan.FromMinutes(5);

            // Contar los viajes que son considerados puntuales.
            var viajesPuntuales = viajesConSalidaReal
                .Count(v => (v.HoraSalidaReal.Value - v.HoraSalidaProgramada) <= umbralRetraso);

            // Calcular el porcentaje de puntualidad.
            var porcentajePuntualidad = (double)viajesPuntuales / viajesConSalidaReal.Count * 100;

            // Redondear el resultado a dos decimales para una mejor presentación.
            return Ok(Math.Round(porcentajePuntualidad, 2));
        }
        [HttpGet("completados/count")]
        public async Task<ActionResult<int>> GetViajesCompletadosCount()
        {
            var count = await context.Viaje.CountAsync(v => v.EstadoViaje == "Completado"); // Asume un campo 'Estado' en el modelo
            return Ok(count);
        }
        // POST: api/Viaje
        [HttpPost]
        public async Task<ActionResult<Viaje>> PostViaje([FromBody] Viaje viaje)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var rutaExiste = await context.Ruta.AnyAsync(r => r.Id == viaje.IdRuta);
            if (!rutaExiste)
            {
                return BadRequest($"La ruta con ID '{viaje.IdRuta}' no existe.");
            }

            var vehiculoExiste = await context.Vehiculo.AnyAsync(v => v.Id == viaje.IdVehiculo);
            if (!vehiculoExiste)
            {
                return BadRequest($"El vehículo con ID '{viaje.IdVehiculo}' no existe.");
            }

            if (viaje.IdHorario.HasValue && !await context.HorarioRecurrente.AnyAsync(h => h.Id == viaje.IdHorario.Value))
            {
                return BadRequest($"El horario con ID '{viaje.IdHorario.Value}' no existe.");
            }

            if (viaje.IdConductor.HasValue && !await context.Conductor.AnyAsync(c => c.Id == viaje.IdConductor.Value))
            {
                return BadRequest($"El conductor con ID '{viaje.IdConductor.Value}' no existe.");
            }

            if (viaje.IdCondicionClimatica.HasValue && !await context.CondicionClimatica.AnyAsync(cc => cc.Id == viaje.IdCondicionClimatica.Value))
            {
                return BadRequest($"La condición climática con ID '{viaje.IdCondicionClimatica.Value}' no existe.");
            }

            viaje.Id = Guid.NewGuid();
            context.Viaje.Add(viaje);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetViaje", new { id = viaje.Id }, viaje);
        }

        // PUT: api/Viaje/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpPut("{id}")]
        public async Task<IActionResult> PutViaje(Guid id, [FromBody] Viaje viaje)
        {
            if (id != viaje.Id)
            {
                return BadRequest("El ID del viaje no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var viajeToUpdate = await context.Viaje.FindAsync(id);
            if (viajeToUpdate == null)
            {
                return NotFound("Viaje no encontrado.");
            }

            // Validaciones para cambios en claves foráneas
            if (viajeToUpdate.IdRuta != viaje.IdRuta && !await context.Ruta.AnyAsync(r => r.Id == viaje.IdRuta))
            {
                return BadRequest($"La ruta con ID '{viaje.IdRuta}' no existe.");
            }
            if (viajeToUpdate.IdVehiculo != viaje.IdVehiculo && !await context.Vehiculo.AnyAsync(v => v.Id == viaje.IdVehiculo))
            {
                return BadRequest($"El vehículo con ID '{viaje.IdVehiculo}' no existe.");
            }
            if (viaje.IdHorario.HasValue && viajeToUpdate.IdHorario != viaje.IdHorario.Value && !await context.HorarioRecurrente.AnyAsync(h => h.Id == viaje.IdHorario.Value))
            {
                return BadRequest($"El horario con ID '{viaje.IdHorario.Value}' no existe.");
            }
            if (viaje.IdConductor.HasValue && viajeToUpdate.IdConductor != viaje.IdConductor.Value && !await context.Conductor.AnyAsync(c => c.Id == viaje.IdConductor.Value))
            {
                return BadRequest($"El conductor con ID '{viaje.IdConductor.Value}' no existe.");
            }
            if (viaje.IdCondicionClimatica.HasValue && viajeToUpdate.IdCondicionClimatica != viaje.IdCondicionClimatica.Value && !await context.CondicionClimatica.AnyAsync(cc => cc.Id == viaje.IdCondicionClimatica.Value))
            {
                return BadRequest($"La condición climática con ID '{viaje.IdCondicionClimatica.Value}' no existe.");
            }

            // Lógica de negocio para actualizaciones de estado
            if (viaje.EstadoViaje == "en_curso" && !viaje.HoraSalidaReal.HasValue)
            {
                return BadRequest("Para cambiar el estado a 'en_curso', la hora de salida real es obligatoria.");
            }
            if (viaje.EstadoViaje == "finalizado" && (!viaje.HoraSalidaReal.HasValue || !viaje.HoraLlegadaReal.HasValue))
            {
                return BadRequest("Para cambiar el estado a 'finalizado', la hora de salida y llegada real son obligatorias.");
            }

            context.Entry(viajeToUpdate).CurrentValues.SetValues(viaje);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Viaje.AnyAsync(e => e.Id == id))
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
