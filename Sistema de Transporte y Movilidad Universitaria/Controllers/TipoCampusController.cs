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
    public class TipoCampusController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoCampusController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoCampus (Solo activos)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoCampus>>> GetTiposCampus()
        {
            return Ok(await context.TipoCampus.Where(tc => !tc.IsDeleted).ToListAsync());
        }

        // GET: api/TipoCampus/all (Todos, incluyendo borrados)
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<TipoCampus>>> GetAllTiposCampus()
        {
            return Ok(await context.TipoCampus.ToListAsync());
        }

        // GET: api/TipoCampus/deleted (Solo borrados)
        [HttpGet("deleted")]
        public async Task<ActionResult<IEnumerable<TipoCampus>>> GetDeletedTiposCampus()
        {
            return Ok(await context.TipoCampus.Where(tc => tc.IsDeleted).ToListAsync());
        }

        // GET: api/TipoCampus/5 (Solo activos)
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoCampus>> GetTipoCampus(int id)
        {
            var tipoCampus = await context.TipoCampus.FirstOrDefaultAsync(tc => tc.Id == id && !tc.IsDeleted);

            if (tipoCampus == null)
            {
                return NotFound("Tipo de campus no encontrado o ha sido borrado.");
            }

            return Ok(tipoCampus);
        }

        // GET: api/TipoCampus/all/5 (Todos, incluyendo borrados)
        [HttpGet("all/{id}")]
        public async Task<ActionResult<TipoCampus>> GetTipoCampusAll(int id)
        {
            var tipoCampus = await context.TipoCampus.FindAsync(id);

            if (tipoCampus == null)
            {
                return NotFound("Tipo de campus no encontrado.");
            }

            return Ok(tipoCampus);
        }

        // GET: api/TipoCampus/nombre/NombreDelCampus (Solo activos)
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<TipoCampus>> GetTipoCampusPorNombre(string nombre)
        {
            var tipoCampus = await context.TipoCampus.FirstOrDefaultAsync(tc => tc.Nombre.ToLower() == nombre.ToLower() && !tc.IsDeleted);

            if (tipoCampus == null)
            {
                return NotFound("Tipo de campus no encontrado o ha sido borrado.");
            }

            return Ok(tipoCampus);
        }

        // GET: api/TipoCampus/nombre/all/NombreDelCampus (Todos, incluyendo borrados)
        [HttpGet("nombre/all/{nombre}")]
        public async Task<ActionResult<TipoCampus>> GetTipoCampusPorNombreAll(string nombre)
        {
            var tipoCampus = await context.TipoCampus.FirstOrDefaultAsync(tc => tc.Nombre.ToLower() == nombre.ToLower());

            if (tipoCampus == null)
            {
                return NotFound("Tipo de campus no encontrado.");
            }

            return Ok(tipoCampus);
        }

        // GET: api/TipoCampus/nombre/deleted/NombreDelCampus (Solo borrados)
        [HttpGet("nombre/deleted/{nombre}")]
        public async Task<ActionResult<TipoCampus>> GetTipoCampusPorNombreDeleted(string nombre)
        {
            var tipoCampus = await context.TipoCampus.FirstOrDefaultAsync(tc => tc.Nombre.ToLower() == nombre.ToLower() && tc.IsDeleted);

            if (tipoCampus == null)
            {
                return NotFound("Tipo de campus borrado no encontrado.");
            }

            return Ok(tipoCampus);
        }

        // POST: api/TipoCampus
        [HttpPost]
        public async Task<ActionResult<TipoCampus>> PostTipoCampus([FromBody] TipoCampus tipoCampus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoCampusExiste = await context.TipoCampus.AnyAsync(tc => tc.Nombre.ToLower() == tipoCampus.Nombre.ToLower() && !tc.IsDeleted);

            if (tipoCampusExiste)
            {
                return BadRequest($"Ya existe un tipo de campus activo llamado '{tipoCampus.Nombre}'.");
            }

            tipoCampus.Id = 0;
            tipoCampus.IsDeleted = false; // Se asegura que se guarde con el estado inicial

            context.TipoCampus.Add(tipoCampus);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoCampus", new { id = tipoCampus.Id }, tipoCampus);
        }

        // PUT: api/TipoCampus/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoCampus(int id, [FromBody] TipoCampus tipoCampus)
        {
            if (id != tipoCampus.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoCampus.FirstOrDefaultAsync(tc => tc.Id == id && !tc.IsDeleted);
            if (tipoToUpdate == null)
            {
                return NotFound("Tipo de campus no encontrado.");
            }

            var tipoDuplicado = await context.TipoCampus.AnyAsync(tc =>
                tc.Nombre.ToLower() == tipoCampus.Nombre.ToLower() &&
                tc.Id != id &&
                !tc.IsDeleted);

            if (tipoDuplicado)
            {
                return BadRequest($"Ya existe otro tipo de campus activo con el nombre '{tipoCampus.Nombre}'.");
            }

            tipoToUpdate.Nombre = tipoCampus.Nombre;
            context.Entry(tipoToUpdate).State = EntityState.Modified;
            context.Entry(tipoToUpdate).Property(tc => tc.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoCampusExists(id))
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

        // PUT: api/TipoCampus/nombre/{nombreDelCampus}
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutTipoCampusPorNombre(string nombre, [FromBody] TipoCampus tipoCampus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoCampus.FirstOrDefaultAsync(tc => tc.Nombre.ToLower() == nombre.ToLower() && !tc.IsDeleted);
            if (tipoToUpdate == null)
            {
                return NotFound($"Tipo de campus '{nombre}' no encontrado.");
            }

            var tipoDuplicado = await context.TipoCampus.AnyAsync(tc =>
                tc.Nombre.ToLower() == tipoCampus.Nombre.ToLower() &&
                tc.Id != tipoToUpdate.Id &&
                !tc.IsDeleted);

            if (tipoDuplicado)
            {
                return BadRequest($"Ya existe otro tipo de campus activo con el nombre '{tipoCampus.Nombre}'.");
            }

            tipoToUpdate.Nombre = tipoCampus.Nombre;
            context.Entry(tipoToUpdate).State = EntityState.Modified;
            context.Entry(tipoToUpdate).Property(tc => tc.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoCampusExists(tipoToUpdate.Id))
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

        // DELETE: api/TipoCampus/5 (Borrado logico)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoCampus(int id)
        {
            var tipoCampus = await context.TipoCampus.FirstOrDefaultAsync(tc => tc.Id == id && !tc.IsDeleted);
            if (tipoCampus == null)
            {
                return NotFound("Tipo de campus no encontrado o ya ha sido borrado.");
            }

            tipoCampus.IsDeleted = true;
            context.Entry(tipoCampus).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoCampusExists(int id)
        {
            return context.TipoCampus.Any(e => e.Id == id);
        }
    }
}
