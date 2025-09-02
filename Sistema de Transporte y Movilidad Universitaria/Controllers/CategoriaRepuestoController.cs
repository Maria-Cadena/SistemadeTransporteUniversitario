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
    public class CategoriaRepuestoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CategoriaRepuestoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/CategoriaRepuesto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaRepuesto>>> GetCategoriasRepuesto()
        {
            return Ok(await context.CategoriaRepuesto.ToListAsync());
        }

        // GET: api/CategoriaRepuesto/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaRepuesto>> GetCategoriaRepuesto(int id)
        {
            var categoriaRepuesto = await context.CategoriaRepuesto.FindAsync(id);

            if (categoriaRepuesto == null)
            {
                return NotFound("Categoría de repuesto no encontrada.");
            }

            return Ok(categoriaRepuesto);
        }

        // POST: api/CategoriaRepuesto
        [HttpPost]
        public async Task<ActionResult<CategoriaRepuesto>> PostCategoriaRepuesto([FromBody] CategoriaRepuestoDto categoriaRepuestoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.CategoriaRepuesto.AnyAsync(cr => cr.Nombre.ToLower() == categoriaRepuestoDto.Nombre.ToLower() && !cr.IsDeleted);
            if (nombreExiste)
            {
                return BadRequest("Ya existe una categoría de repuesto activa con el mismo nombre.");
            }

            var categoriaRepuesto = new CategoriaRepuesto
            {
                Nombre = categoriaRepuestoDto.Nombre,
                IsDeleted = false 
            };

            context.CategoriaRepuesto.Add(categoriaRepuesto);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCategoriaRepuesto", new { id = categoriaRepuesto.Id }, categoriaRepuesto);
        }
        // PUT: api/CategoriaRepuesto/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategoriaRepuesto(int id, [FromBody] CategoriaRepuesto categoriaRepuesto)
        {
            if (id != categoriaRepuesto.Id)
            {
                return BadRequest("El ID de la categoría de repuesto no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var categoriaToUpdate = await context.CategoriaRepuesto.FindAsync(id);
            if (categoriaToUpdate == null)
            {
                return NotFound("Categoría de repuesto no encontrada.");
            }

            var nombreDuplicado = await context.CategoriaRepuesto.AnyAsync(cr =>
                cr.Nombre.ToLower() == categoriaRepuesto.Nombre.ToLower() && cr.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otra categoría de repuesto con el mismo nombre.");
            }

            context.Entry(categoriaToUpdate).CurrentValues.SetValues(categoriaRepuesto);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.CategoriaRepuesto.AnyAsync(e => e.Id == id))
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
        public async Task<IActionResult> DeleteCategoriaRepuesto(int id)
        {
            var categoriaRepuesto = await context.CategoriaRepuesto.FindAsync(id);
            if (categoriaRepuesto == null)
            {
                return NotFound();
            }

            categoriaRepuesto.IsDeleted = true;

            if (categoriaRepuesto.IsDeleted)
            {
                return BadRequest("La categoría de repuesto ya está eliminada.");
            }

            await context.SaveChangesAsync();

            return NoContent(); 
        }
        public class CategoriaRepuestoDto
        {
            [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
            [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
            public string Nombre { get; set; }
        }

    }
}
