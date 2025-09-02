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
    public class PaisController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public PaisController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pais>>> GetPaises()
        {
            // Solo se obtienen los países que no están marcados como eliminados.
            var paises = await context.Pais.Where(p => !p.IsDeleted).ToListAsync();
            return Ok(paises);
        }

        // GET: api/Pais/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Pais>> GetPais(int id)
        {
            // Busca por ID y solo si no está eliminado.
            var pais = await context.Pais.FindAsync(id);
            if (pais == null || pais.IsDeleted)
            {
                return NotFound("País no encontrado o ha sido eliminado.");
            }
            return Ok(pais);
        }

        // POST: api/Pais
        [HttpPost]
        public async Task<ActionResult<Pais>> PostPais([FromBody] Pais pais)
        {
            // Validación del estado del modelo de forma explícita.
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validación de datos duplicados por 'Nombre' y 'CodigoIso'.
            var nombreExiste = await context.Pais.AnyAsync(p => p.Nombre.ToLower() == pais.Nombre.ToLower() && !p.IsDeleted);
            if (nombreExiste)
            {
                return BadRequest("Ya existe un país con ese nombre.");
            }

            var codigoIsoExiste = await context.Pais.AnyAsync(p => p.CodigoIso.ToUpper() == pais.CodigoIso.ToUpper() && !p.IsDeleted);
            if (codigoIsoExiste)
            {
                return BadRequest("Ya existe un país con ese código ISO.");
            }

            // Se asegura que el ID no se establezca manualmente.
            pais.Id = 0;

            context.Pais.Add(pais);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetPais", new { id = pais.Id }, pais);
        }

        // PUT: api/Pais/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPais(int id, [FromBody] Pais pais)
        {
            if (id != pais.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validar que el país a actualizar exista y no esté eliminado.
            var paisToUpdate = await context.Pais.FindAsync(id);
            if (paisToUpdate == null || paisToUpdate.IsDeleted)
            {
                return NotFound("País no encontrado o ha sido eliminado.");
            }

            // Validar si el nuevo nombre o código ISO ya existen en otro registro.
            var nombreExiste = await context.Pais.AnyAsync(p => p.Nombre.ToLower() == pais.Nombre.ToLower() && p.Id != id && !p.IsDeleted);
            if (nombreExiste)
            {
                return BadRequest("Ya existe un país con ese nombre.");
            }

            var codigoIsoExiste = await context.Pais.AnyAsync(p => p.CodigoIso.ToUpper() == pais.CodigoIso.ToUpper() && p.Id != id && !p.IsDeleted);
            if (codigoIsoExiste)
            {
                return BadRequest("Ya existe un país con ese código ISO.");
            }

            // Actualizar solo las propiedades necesarias.
            context.Entry(paisToUpdate).CurrentValues.SetValues(pais);
            context.Entry(paisToUpdate).Property(p => p.IsDeleted).IsModified = false; // Evita que se actualice IsDeleted.

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PaisExists(id))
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

        // DELETE: api/Pais/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePais(int id)
        {
            var pais = await context.Pais.FindAsync(id);
            if (pais == null || pais.IsDeleted)
            {
                return NotFound("País no encontrado o ya ha sido eliminado.");
            }

            // Se marca el registro como eliminado en lugar de borrarlo de la base de datos.
            pais.IsDeleted = true;
            context.Entry(pais).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool PaisExists(int id)
        {
            return context.Pais.Any(e => e.Id == id && !e.IsDeleted);
        }
    }
}
