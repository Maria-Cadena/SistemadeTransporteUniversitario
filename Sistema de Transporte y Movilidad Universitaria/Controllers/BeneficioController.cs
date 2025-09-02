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
    public class BeneficioController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public BeneficioController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Beneficio>>> GetBeneficiosActivos()
        {
            return Ok(await context.Beneficio.Where(b => !b.IsDeleted).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Beneficio>> GetBeneficio(int id)
        {
            var beneficio = await context.Beneficio.FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);

            if (beneficio == null)
            {
                return NotFound("El beneficio no se encontró o ha sido eliminado.");
            }

            return Ok(beneficio);
        }

        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<Beneficio>> GetBeneficioPorNombre(string nombre)
        {
            var beneficio = await context.Beneficio.FirstOrDefaultAsync(b => b.Nombre.ToLower() == nombre.ToLower() && !b.IsDeleted);

            if (beneficio == null)
            {
                return NotFound($"No se encontró un beneficio activo con el nombre '{nombre}'.");
            }

            return Ok(beneficio);
        }

        [HttpGet("admin/todos")]
        public async Task<ActionResult<IEnumerable<Beneficio>>> GetTodosLosBeneficios()
        {
            return Ok(await context.Beneficio.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<Beneficio>> PostBeneficio([FromBody] BeneficioDto beneficioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check for a duplicate active benefit by name
            var nombreExiste = await context.Beneficio.AnyAsync(b => b.Nombre.ToLower() == beneficioDto.Nombre.ToLower() && !b.IsDeleted);
            if (nombreExiste)
            {
                return Conflict($"Ya existe un beneficio con el nombre '{beneficioDto.Nombre}'.");
            }

            var beneficio = new Beneficio
            {
                Nombre = beneficioDto.Nombre,
                Descripcion = beneficioDto.Descripcion,
                IsDeleted = false 
            };

            context.Beneficio.Add(beneficio);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetBeneficio", new { id = beneficio.Id }, beneficio);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBeneficio(int id, [FromBody] Beneficio beneficio)
        {
            if (id != beneficio.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var beneficioToUpdate = await context.Beneficio.FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);
            if (beneficioToUpdate == null)
            {
                return NotFound("El beneficio no se encontró o ya ha sido eliminado.");
            }

            var nombreDuplicado = await context.Beneficio.AnyAsync(b => b.Nombre.ToLower() == beneficio.Nombre.ToLower() && b.Id != id && !b.IsDeleted);
            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otro beneficio activo con el nombre '{beneficio.Nombre}'.");
            }

            beneficioToUpdate.Nombre = beneficio.Nombre;
            beneficioToUpdate.Descripcion = beneficio.Descripcion;
            context.Entry(beneficioToUpdate).State = EntityState.Modified;
            context.Entry(beneficioToUpdate).Property(b => b.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BeneficioExists(id))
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBeneficio(int id)
        {
            var beneficio = await context.Beneficio.FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);
            if (beneficio == null)
            {
                return NotFound("El beneficio no se encontró o ya ha sido eliminado.");
            }

            beneficio.IsDeleted = true;
            context.Entry(beneficio).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool BeneficioExists(int id)
        {
            return context.Beneficio.Any(e => e.Id == id && !e.IsDeleted);
        }
        public class BeneficioDto
        {
            [Required(ErrorMessage = "El nombre del beneficio es obligatorio.")]
            [StringLength(100, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 100 caracteres.")]
            public string Nombre { get; set; }

            [StringLength(2000, ErrorMessage = "La descripción no debe exceder los 2000 caracteres.")]
            public string? Descripcion { get; set; }
        }
    }
}
