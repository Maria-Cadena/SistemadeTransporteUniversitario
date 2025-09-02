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
    public class TipoUbicacionController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoUbicacionController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoUbicacion (Solo activos)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoUbicacion>>> GetTiposUbicacion()
        {
            return Ok(await context.TipoUbicacion.Where(tu => !tu.IsDeleted).ToListAsync());
        }

        // GET: api/TipoUbicacion/all (Todos, incluyendo borrados)
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<TipoUbicacion>>> GetAllTiposUbicacion()
        {
            return Ok(await context.TipoUbicacion.ToListAsync());
        }

        // GET: api/TipoUbicacion/deleted (Solo borrados)
        [HttpGet("deleted")]
        public async Task<ActionResult<IEnumerable<TipoUbicacion>>> GetDeletedTiposUbicacion()
        {
            return Ok(await context.TipoUbicacion.Where(tu => tu.IsDeleted).ToListAsync());
        }

        // GET: api/TipoUbicacion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoUbicacion>> GetTipoUbicacion(int id)
        {
            var tipoUbicacion = await context.TipoUbicacion.FirstOrDefaultAsync(tu => tu.Id == id && !tu.IsDeleted);

            if (tipoUbicacion == null)
            {
                return NotFound("Tipo de ubicación no encontrado o ha sido eliminado.");
            }

            return Ok(tipoUbicacion);
        }

        // GET: api/TipoUbicacion/all/5
        [HttpGet("all/{id}")]
        public async Task<ActionResult<TipoUbicacion>> GetTipoUbicacionAll(int id)
        {
            var tipoUbicacion = await context.TipoUbicacion.FindAsync(id);

            if (tipoUbicacion == null)
            {
                return NotFound("Tipo de ubicación no encontrado.");
            }

            return Ok(tipoUbicacion);
        }

        // GET: api/TipoUbicacion/nombre/NombreUbicacion
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<TipoUbicacion>> GetTipoUbicacionPorNombre(string nombre)
        {
            var tipoUbicacion = await context.TipoUbicacion.FirstOrDefaultAsync(tu => tu.Nombre.ToLower() == nombre.ToLower() && !tu.IsDeleted);

            if (tipoUbicacion == null)
            {
                return NotFound($"Tipo de ubicación '{nombre}' no encontrado o ha sido eliminado.");
            }

            return Ok(tipoUbicacion);
        }

        // GET: api/TipoUbicacion/nombre/all/NombreUbicacion
        [HttpGet("nombre/all/{nombre}")]
        public async Task<ActionResult<TipoUbicacion>> GetTipoUbicacionPorNombreAll(string nombre)
        {
            var tipoUbicacion = await context.TipoUbicacion.FirstOrDefaultAsync(tu => tu.Nombre.ToLower() == nombre.ToLower());

            if (tipoUbicacion == null)
            {
                return NotFound($"Tipo de ubicación '{nombre}' no encontrado.");
            }

            return Ok(tipoUbicacion);
        }


        // POST: api/TipoUbicacion
        [HttpPost]
        public async Task<ActionResult<TipoUbicacion>> PostTipoUbicacion([FromBody] TipoUbicacion tipoUbicacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoUbicacionExiste = await context.TipoUbicacion.AnyAsync(tu =>
                tu.Nombre.ToLower() == tipoUbicacion.Nombre.ToLower() && !tu.IsDeleted);

            if (tipoUbicacionExiste)
            {
                return BadRequest($"Ya existe un tipo de ubicación activo llamado '{tipoUbicacion.Nombre}'.");
            }

            tipoUbicacion.Id = 0;
            tipoUbicacion.IsDeleted = false;

            context.TipoUbicacion.Add(tipoUbicacion);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoUbicacion", new { id = tipoUbicacion.Id }, tipoUbicacion);
        }

        // PUT: api/TipoUbicacion/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoUbicacion(int id, [FromBody] TipoUbicacion tipoUbicacion)
        {
            if (id != tipoUbicacion.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoUbicacionToUpdate = await context.TipoUbicacion.FirstOrDefaultAsync(tu => tu.Id == id && !tu.IsDeleted);
            if (tipoUbicacionToUpdate == null)
            {
                return NotFound("Tipo de ubicación no encontrado o ha sido eliminado.");
            }

            var tipoUbicacionDuplicado = await context.TipoUbicacion.AnyAsync(tu =>
                tu.Nombre.ToLower() == tipoUbicacion.Nombre.ToLower() &&
                tu.Id != id &&
                !tu.IsDeleted);

            if (tipoUbicacionDuplicado)
            {
                return BadRequest($"Ya existe otro tipo de ubicación activo con el nombre '{tipoUbicacion.Nombre}'.");
            }

            tipoUbicacionToUpdate.Nombre = tipoUbicacion.Nombre;
            context.Entry(tipoUbicacionToUpdate).State = EntityState.Modified;
            context.Entry(tipoUbicacionToUpdate).Property(tu => tu.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoUbicacionExists(id))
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

        // PUT: api/TipoUbicacion/nombre/NombreUbicacion
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutTipoUbicacionPorNombre(string nombre, [FromBody] TipoUbicacion tipoUbicacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoUbicacionToUpdate = await context.TipoUbicacion.FirstOrDefaultAsync(tu => tu.Nombre.ToLower() == nombre.ToLower() && !tu.IsDeleted);
            if (tipoUbicacionToUpdate == null)
            {
                return NotFound($"Tipo de ubicación '{nombre}' no encontrado o ha sido eliminado.");
            }

            var tipoUbicacionDuplicado = await context.TipoUbicacion.AnyAsync(tu =>
                tu.Nombre.ToLower() == tipoUbicacion.Nombre.ToLower() &&
                tu.Id != tipoUbicacionToUpdate.Id &&
                !tu.IsDeleted);

            if (tipoUbicacionDuplicado)
            {
                return BadRequest($"Ya existe otro tipo de ubicación activo con el nombre '{tipoUbicacion.Nombre}'.");
            }

            tipoUbicacionToUpdate.Nombre = tipoUbicacion.Nombre;
            context.Entry(tipoUbicacionToUpdate).State = EntityState.Modified;
            context.Entry(tipoUbicacionToUpdate).Property(tu => tu.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoUbicacionExists(tipoUbicacionToUpdate.Id))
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

        // DELETE: api/TipoUbicacion/5 (Borrado logico)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoUbicacion(int id)
        {
            var tipoUbicacion = await context.TipoUbicacion.FirstOrDefaultAsync(tu => tu.Id == id && !tu.IsDeleted);
            if (tipoUbicacion == null)
            {
                return NotFound("Tipo de ubicación no encontrado o ya ha sido eliminado.");
            }

            tipoUbicacion.IsDeleted = true;
            context.Entry(tipoUbicacion).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoUbicacionExists(int id)
        {
            return context.TipoUbicacion.Any(e => e.Id == id && !e.IsDeleted);
        }
    }
}
