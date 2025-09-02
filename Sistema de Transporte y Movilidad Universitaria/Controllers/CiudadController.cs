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
    public class CiudadController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CiudadController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Ciudad
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ciudad>>> GetCiudades()
        {
            // Solo devuelve las ciudades que no están eliminadas.
            var ciudades = await context.Ciudad.Where(c => !c.IsDeleted).ToListAsync();
            return Ok(ciudades);
        }

        // GET: api/Ciudad/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ciudad>> GetCiudad(int id)
        {
            var ciudad = await context.Ciudad.FindAsync(id);

            // Verifica si la ciudad existe y no está eliminada.
            if (ciudad == null || ciudad.IsDeleted)
            {
                return NotFound("Ciudad no encontrada o ha sido eliminada.");
            }

            return Ok(ciudad);
        }
        // GET: api/Ciudad/por-pais/{nombrePais}
        [HttpGet("por-pais/{nombrePais}")]
        public async Task<ActionResult<IEnumerable<Ciudad>>> GetCiudadesByPais(string nombrePais)
        {
            var ciudades = await context.Ciudad
                .Include(c => c.Pais) // Includes the related Pais entity
                .Where(c => c.Pais.Nombre.ToLower() == nombrePais.ToLower() && !c.IsDeleted)
                .ToListAsync();

            if (ciudades == null || !ciudades.Any())
            {
                return NotFound($"No se encontraron ciudades para el país '{nombrePais}' o el país no existe.");
            }

            return Ok(ciudades);
        }
        // POST: api/Ciudad
        [HttpPost]
        public async Task<ActionResult<Ciudad>> PostCiudad([FromBody] CiudadDto ciudadDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validación de existencia del país.
            var paisExiste = await context.Pais.AnyAsync(p => p.Id == ciudadDto.IdPais && !p.IsDeleted);
            if (!paisExiste)
            {
                return BadRequest($"El país con ID '{ciudadDto.IdPais}' no existe o ha sido eliminado.");
            }

            // Validación de duplicados por nombre de ciudad dentro del mismo país.
            var ciudadExiste = await context.Ciudad.AnyAsync(c =>
                c.Nombre.ToLower() == ciudadDto.Nombre.ToLower() &&
                c.IdPais == ciudadDto.IdPais &&
                !c.IsDeleted);

            if (ciudadExiste)
            {
                return BadRequest($"Ya existe una ciudad llamada '{ciudadDto.Nombre}' en el país con ID '{ciudadDto.IdPais}'.");
            }

            var ciudad = new Ciudad
            {
                Nombre = ciudadDto.Nombre,
                IdPais = ciudadDto.IdPais,
                IsDeleted = false
            };

            context.Ciudad.Add(ciudad);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCiudad", new { id = ciudad.Id }, ciudad);
        }
        [HttpPost("PorNombrePais")]
        public async Task<ActionResult<Ciudad>> PostCiudadPorNombrePais([FromBody] CiudadPorNombrePaisDto ciudadDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 1. Encontrar y validar el país por su nombre.
            var pais = await context.Pais.FirstOrDefaultAsync(p => p.Nombre.ToLower() == ciudadDto.NombrePais.ToLower() && !p.IsDeleted);
            if (pais == null)
            {
                return BadRequest($"El país con nombre '{ciudadDto.NombrePais}' no existe o ha sido eliminado.");
            }

            // 2. Usar el ID del país encontrado para la validación de duplicados.
            var ciudadExiste = await context.Ciudad.AnyAsync(c =>
                c.Nombre.ToLower() == ciudadDto.NombreCiudad.ToLower() &&
                c.IdPais == pais.Id &&
                !c.IsDeleted);

            if (ciudadExiste)
            {
                return BadRequest($"Ya existe una ciudad llamada '{ciudadDto.NombreCiudad}' en el país '{pais.Nombre}'.");
            }

            // 3. Crear el nuevo objeto Ciudad usando el ID del país.
            var ciudad = new Ciudad
            {
                Nombre = ciudadDto.NombreCiudad,
                IdPais = pais.Id, // Se asigna el Id del país encontrado
                IsDeleted = false
            };

            context.Ciudad.Add(ciudad);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCiudad", new { id = ciudad.Id }, ciudad);
        }// PUT: api/Ciudad/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCiudad(int id, [FromBody] Ciudad ciudad)
        {
            if (id != ciudad.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verifica si la ciudad a actualizar existe y no está eliminada.
            var ciudadToUpdate = await context.Ciudad.FindAsync(id);
            if (ciudadToUpdate == null || ciudadToUpdate.IsDeleted)
            {
                return NotFound("Ciudad no encontrada o ha sido eliminada.");
            }

            // Validación de existencia del país, en caso de que se cambie.
            var paisExiste = await context.Pais.AnyAsync(p => p.Id == ciudad.IdPais && !p.IsDeleted);
            if (!paisExiste)
            {
                return BadRequest($"El país con ID '{ciudad.IdPais}' no existe o ha sido eliminado.");
            }

            // Validación de duplicados para el nuevo nombre y/o país.
            var ciudadDuplicada = await context.Ciudad.AnyAsync(c =>
                c.Nombre.ToLower() == ciudad.Nombre.ToLower() &&
                c.IdPais == ciudad.IdPais &&
                c.Id != id &&
                !c.IsDeleted);

            if (ciudadDuplicada)
            {
                return BadRequest($"Ya existe una ciudad con el nombre '{ciudad.Nombre}' en el país con ID '{ciudad.IdPais}'.");
            }

            context.Entry(ciudadToUpdate).CurrentValues.SetValues(ciudad);
            context.Entry(ciudadToUpdate).Property(c => c.IsDeleted).IsModified = false; // Evita actualizar la propiedad IsDeleted.

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CiudadExists(id))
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
        [HttpPut("{nombre}")]
        public async Task<IActionResult> PutCiudad(string nombre, [FromBody] CiudadDto ciudadDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ciudadToUpdate = await context.Ciudad
                .FirstOrDefaultAsync(c => c.Nombre.ToLower() == nombre.ToLower() && !c.IsDeleted);

            if (ciudadToUpdate == null)
            {
                return NotFound("Ciudad no encontrada o ha sido eliminada.");
            }

            var paisExiste = await context.Pais.AnyAsync(p => p.Id == ciudadDto.IdPais && !p.IsDeleted);
            if (!paisExiste)
            {
                return BadRequest($"El país con ID '{ciudadDto.IdPais}' no existe o ha sido eliminado.");
            }

            var ciudadDuplicada = await context.Ciudad.AnyAsync(c =>
                c.Nombre.ToLower() == ciudadDto.Nombre.ToLower() &&
                c.IdPais == ciudadDto.IdPais &&
                c.Id != ciudadToUpdate.Id &&
                !c.IsDeleted);

            if (ciudadDuplicada)
            {
                return BadRequest($"Ya existe una ciudad con el nombre '{ciudadDto.Nombre}' en el país con ID '{ciudadDto.IdPais}'.");
            }

            ciudadToUpdate.Nombre = ciudadDto.Nombre;
            ciudadToUpdate.IdPais = ciudadDto.IdPais;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!context.Ciudad.Any(c => c.Id == ciudadToUpdate.Id && !c.IsDeleted))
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
        // DELETE: api/Ciudad/5 (soft delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCiudad(int id)
        {
            var ciudad = await context.Ciudad.FindAsync(id);
            if (ciudad == null || ciudad.IsDeleted)
            {
                return NotFound("Ciudad no encontrada o ya ha sido eliminada.");
            }

            // Se marca el registro como eliminado.
            ciudad.IsDeleted = true;
            context.Entry(ciudad).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }
        // DELETE: api/Ciudad/{nombre} (soft delete)
        [HttpDelete("{nombre}")]
        public async Task<IActionResult> DeleteCiudad(string nombre)
        {
            var ciudad = await context.Ciudad
                .FirstOrDefaultAsync(c => c.Nombre.ToLower() == nombre.ToLower() && !c.IsDeleted);

            if (ciudad == null)
            {
                return NotFound("Ciudad no encontrada o ya ha sido eliminada.");
            }

            ciudad.IsDeleted = true;
            context.Entry(ciudad).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }
        private bool CiudadExists(int id)
        {
            return context.Ciudad.Any(e => e.Id == id && !e.IsDeleted);
        }
        public class CiudadDto
        {
            [Required(ErrorMessage = "El nombre de la ciudad es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre de la ciudad debe tener entre 2 y 100 caracteres.")]
            [RegularExpression(@"^[a-zA-ZÁÉÍÓÚáéíóúñÑ\s'-]+$", ErrorMessage = "El nombre de la ciudad solo puede contener letras y espacios.")]
            public string Nombre { get; set; }

            [Required(ErrorMessage = "El país es obligatorio.")]
            public int IdPais { get; set; }
        }
        public class CiudadPorNombrePaisDto
        {
            [Required(ErrorMessage = "El nombre de la ciudad es obligatorio.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre de la ciudad debe tener entre 2 y 100 caracteres.")]
            [RegularExpression(@"^[a-zA-ZÁÉÍÓÚáéíóúñÑ\s'-]+$", ErrorMessage = "El nombre de la ciudad solo puede contener letras y espacios.")]
            public string NombreCiudad { get; set; }

            [Required(ErrorMessage = "El nombre del país es obligatorio.")]
            [StringLength(100, MinimumLength = 3)]
            public string NombrePais { get; set; }
        }
    }
}
