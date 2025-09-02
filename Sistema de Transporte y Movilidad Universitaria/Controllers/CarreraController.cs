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
    public class CarreraController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CarreraController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Carrera
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Carrera>>> GetCarreras()
        {
            return Ok(await context.Carrera.ToListAsync());
        }

        // GET: api/Carrera/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Carrera>> GetCarrera(int id)
        {
            var carrera = await context.Carrera.FindAsync(id);

            if (carrera == null)
            {
                return NotFound("Carrera no encontrada.");
            }

            return Ok(carrera);
        }

        // POST: api/Carrera
        [HttpPost]
        public async Task<ActionResult<Carrera>> PostCarrera([FromBody] Carrera carrera)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validar que la Facultad asociada exista.
            var facultadExiste = await context.Facultad.AnyAsync(f => f.Id == carrera.IdFacultad);
            if (!facultadExiste)
            {
                return BadRequest($"La facultad con ID '{carrera.IdFacultad}' no existe.");
            }

            // Validación de unicidad por nombre de la carrera.
            var carreraExiste = await context.Carrera.AnyAsync(c =>
                c.Nombre.ToLower() == carrera.Nombre.ToLower());

            if (carreraExiste)
            {
                return BadRequest($"Ya existe una carrera con el nombre '{carrera.Nombre}'.");
            }

            // Se asegura que el ID sea generado por la base de datos.
            carrera.Id = 0;
            context.Carrera.Add(carrera);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCarrera", new { id = carrera.Id }, carrera);
        }

        // PUT: api/Carrera/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCarrera(int id, [FromBody] Carrera carrera)
        {
            if (id != carrera.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verifica si la carrera a actualizar existe.
            var carreraToUpdate = await context.Carrera.FindAsync(id);
            if (carreraToUpdate == null)
            {
                return NotFound("Carrera no encontrada.");
            }

            // Validar que la nueva Facultad asociada exista si ha cambiado.
            if (carreraToUpdate.IdFacultad != carrera.IdFacultad)
            {
                var facultadExiste = await context.Facultad.AnyAsync(f => f.Id == carrera.IdFacultad);
                if (!facultadExiste)
                {
                    return BadRequest($"La facultad con ID '{carrera.IdFacultad}' no existe.");
                }
            }

            // Validación de unicidad para la actualización.
            var carreraDuplicada = await context.Carrera.AnyAsync(c =>
                c.Nombre.ToLower() == carrera.Nombre.ToLower() &&
                c.Id != id);

            if (carreraDuplicada)
            {
                return BadRequest($"Ya existe otra carrera con el nombre '{carrera.Nombre}'.");
            }

            context.Entry(carreraToUpdate).CurrentValues.SetValues(carrera);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Manejo de la excepción de concurrencia.
                if (!await context.Carrera.AnyAsync(c => c.Id == id))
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
