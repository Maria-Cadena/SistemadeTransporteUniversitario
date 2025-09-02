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
    public class CategoriaRutaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CategoriaRutaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/CategoriaRuta
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaRuta>>> GetCategoriasRuta()
        {
            return Ok(await context.CategoriaRuta.ToListAsync());
        }

        // GET: api/CategoriaRuta/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaRuta>> GetCategoriaRuta(int id)
        {
            var categoriaRuta = await context.CategoriaRuta.FindAsync(id);

            if (categoriaRuta == null)
            {
                return NotFound("Categoría de ruta no encontrada.");
            }

            return Ok(categoriaRuta);
        }

        // POST: api/CategoriaRuta
        [HttpPost]
        public async Task<ActionResult<CategoriaRuta>> PostCategoriaRuta([FromBody] CategoriaRuta categoriaRuta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.CategoriaRuta.AnyAsync(cr => cr.Nombre.ToLower() == categoriaRuta.Nombre.ToLower());
            if (nombreExiste)
            {
                return BadRequest("Ya existe una categoría de ruta con el mismo nombre.");
            }

            context.CategoriaRuta.Add(categoriaRuta);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCategoriaRuta", new { id = categoriaRuta.Id }, categoriaRuta);
        }

        // PUT: api/CategoriaRuta/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategoriaRuta(int id, [FromBody] CategoriaRuta categoriaRuta)
        {
            if (id != categoriaRuta.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var categoriaToUpdate = await context.CategoriaRuta.FindAsync(id);
            if (categoriaToUpdate == null)
            {
                return NotFound("Categoría de ruta no encontrada.");
            }

            var nombreDuplicado = await context.CategoriaRuta.AnyAsync(cr =>
                cr.Nombre.ToLower() == categoriaRuta.Nombre.ToLower() && cr.Id != id);

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otra categoría de ruta con el mismo nombre.");
            }

            context.Entry(categoriaToUpdate).CurrentValues.SetValues(categoriaRuta);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.CategoriaRuta.AnyAsync(e => e.Id == id))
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
