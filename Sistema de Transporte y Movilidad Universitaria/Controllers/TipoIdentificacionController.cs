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
    public class TipoIdentificacionController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoIdentificacionController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoIdentificacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoIdentificacion>>> GetTiposIdentificacion()
        {

            return Ok(await context.TipoIdentificacion.Where(ti => !ti.IsDeleted).ToListAsync());
        }

        // GET: api/TipoIdentificacion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoIdentificacion>> GetTipoIdentificacion(int id)
        {
            var tipoIdentificacion = await context.TipoIdentificacion.FirstOrDefaultAsync(ti => ti.Id == id && !ti.IsDeleted);

            if (tipoIdentificacion == null)
            {
                return NotFound("No se encontro el tipo de identificacion.");
            }

            return Ok(tipoIdentificacion);
        }

        // GET: api/TipoIdentificacion/nombre/Cedula de Identidad
        [HttpGet("IdentificacionActiva/{nombre}")]
        public async Task<ActionResult<TipoIdentificacion>> GetTipoIdentificacionPorNombre(string nombre)
        {
            var tipoIdentificacion = await context.TipoIdentificacion
                                                    .FirstOrDefaultAsync(ti => ti.Nombre.ToLower() == nombre.ToLower() && !ti.IsDeleted);

            if (tipoIdentificacion == null)
            {
                return NotFound($"No se encontro el tipo de identificacion con el nombre '{nombre}'.");
            }

            return Ok(tipoIdentificacion);
        }

        // GET: api/TipoIdentificacion/nombre/Cedula de Identidad
        [HttpGet("TipoIdentifacion/{nombre}")]
        public async Task<ActionResult<TipoIdentificacion>> GetTipoIdentificacionPorNombreSinImportar(string nombre)
        {
            var tipoIdentificacion = await context.TipoIdentificacion
                .FirstOrDefaultAsync(ti => ti.Nombre.ToLower() == nombre.ToLower());

            if (tipoIdentificacion == null)
            {
                return NotFound($"No se encontro el tipo de identificacion con el nombre '{nombre}'.");
            }

            return Ok(tipoIdentificacion);
        }

        // POST: api/TipoIdentificacion
        [HttpPost]
        public async Task<ActionResult<TipoIdentificacion>> PostTipoIdentificacion([FromBody] TipoIdentificacionDto tipoIdentificacionDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.TipoIdentificacion.AnyAsync(ti =>
                ti.Nombre.ToLower() == tipoIdentificacionDto.Nombre.ToLower() && !ti.IsDeleted);

            if (nombreExiste)
            {
                return Conflict($"Ya existe un tipo de identificacion llamado '{tipoIdentificacionDto.Nombre}'.");
            }

            var tipoIdentificacion = new TipoIdentificacion
            {
                Nombre = tipoIdentificacionDto.Nombre,
                IsDeleted = false
            };

            context.TipoIdentificacion.Add(tipoIdentificacion);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoIdentificacionById", new { id = tipoIdentificacion.Id }, tipoIdentificacion);
        }

        // PUT: api/TipoIdentificacion/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoIdentificacion(int id, [FromBody] TipoIdentificacion tipoIdentificacion)
        {
            if (id != tipoIdentificacion.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoIdentificacion.FindAsync(id);
            if (tipoToUpdate == null || tipoToUpdate.IsDeleted)
            {
                return NotFound("No se encontro el tipo de identificacion.");
            }

            var nombreDuplicado = await context.TipoIdentificacion.AnyAsync(ti =>
                ti.Nombre.ToLower() == tipoIdentificacion.Nombre.ToLower() &&
                ti.Id != id &&
                !ti.IsDeleted);

            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otro tipo de identificacion con el nombre '{tipoIdentificacion.Nombre}'.");
            }

            context.Entry(tipoToUpdate).CurrentValues.SetValues(tipoIdentificacion);
            context.Entry(tipoToUpdate).Property(ti => ti.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoIdentificacionExists(id))
                {
                    return NotFound("No se encontro el tipo de identificacion para actualizar.");
                }
                else
                {
                    throw;
                }
            }
            return NoContent();
        }
        [HttpPut("TipoIdentificacion/{nombre}")]
        public async Task<IActionResult> PutTipoIdentificacionByNombre(string nombre, [FromBody] TipoIdentificacionDto tipoIdentificacionDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoIdentificacion.FirstOrDefaultAsync(ti => ti.Nombre.ToLower() == nombre.ToLower() && !ti.IsDeleted);
            if (tipoToUpdate == null)
            {
                return NotFound("No se encontro el tipo de identificacion.");
            }

            var nombreDuplicado = await context.TipoIdentificacion.AnyAsync(ti =>
                ti.Nombre.ToLower() == tipoIdentificacionDto.Nombre.ToLower() &&
                ti.Id != tipoToUpdate.Id &&
                !ti.IsDeleted);

            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otro tipo de identificacion con el nombre '{tipoIdentificacionDto.Nombre}'.");
            }

            tipoToUpdate.Nombre = tipoIdentificacionDto.Nombre;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoIdentificacionExists(tipoToUpdate.Id))
                {
                    return NotFound("No se encontro el tipo de identificacion para actualizar.");
                }
                else
                {
                    throw;
                }
            }
            return NoContent();
        }

        // DELETE: api/TipoIdentificacion/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoIdentificacion(int id)
        {
            var tipoIdentificacion = await context.TipoIdentificacion.FindAsync(id);
            if (tipoIdentificacion == null || tipoIdentificacion.IsDeleted)
            {
                return NotFound("No se encontro el tipo de identificacion.");
            }

            tipoIdentificacion.IsDeleted = true;
            context.Entry(tipoIdentificacion).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }
        [HttpDelete("nombre/{nombre}")]
        public async Task<IActionResult> DeleteTipoIdentificacionByNombre(string nombre)
        {
            var tipoIdentificacion = await context.TipoIdentificacion.FirstOrDefaultAsync(ti => ti.Nombre.ToLower() == nombre.ToLower() && !ti.IsDeleted);
            if (tipoIdentificacion == null)
            {
                return NotFound("No se encontro el tipo de identificacion.");
            }

            tipoIdentificacion.IsDeleted = true;
            context.Entry(tipoIdentificacion).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return NoContent();
        }
        private bool TipoIdentificacionExists(int id)
        {
            return context.TipoIdentificacion.Any(e => e.Id == id && !e.IsDeleted);
        }
        public class TipoIdentificacionDto
        {
            [Required(ErrorMessage = "El nombre es obligatorio")]
            [StringLength(50, MinimumLength = 3)]
            public string Nombre { get; set; }
        }
    }
}
