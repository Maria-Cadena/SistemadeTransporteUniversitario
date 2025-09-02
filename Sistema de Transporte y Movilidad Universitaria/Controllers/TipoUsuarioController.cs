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
    public class TipoUsuarioController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoUsuarioController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoUsuario
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoUsuario>>> GetTiposUsuario()
        {
            // Se filtran los resultados para mostrar solo los tipos de usuario no eliminados.
            return Ok(await context.TipoUsuario.Where(tu => !tu.IsDeleted).ToListAsync());
        }

        // GET: api/TipoUsuario/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<TipoUsuario>>> GetAllTiposUsuario()
        {
            // Devuelve todos los tipos de usuario, incluyendo los eliminados lógicamente.
            return Ok(await context.TipoUsuario.ToListAsync());
        }

        // GET: api/TipoUsuario/deleted
        [HttpGet("deleted")]
        public async Task<ActionResult<IEnumerable<TipoUsuario>>> GetDeletedTiposUsuario()
        {
            // Devuelve solo los tipos de usuario que han sido eliminados lógicamente.
            return Ok(await context.TipoUsuario.Where(tu => tu.IsDeleted).ToListAsync());
        }

        // GET: api/TipoUsuario/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoUsuario>> GetTipoUsuario(int id)
        {
            var tipoUsuario = await context.TipoUsuario.FindAsync(id);

            // Se verifica si el tipo de usuario existe y no ha sido eliminado.
            if (tipoUsuario == null || tipoUsuario.IsDeleted)
            {
                return NotFound("Tipo de usuario no encontrado o ha sido eliminado.");
            }

            return Ok(tipoUsuario);
        }

        // GET: api/TipoUsuario/nombre/nombre_tipo_usuario
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<TipoUsuario>> GetTipoUsuarioPorNombre(string nombre)
        {
            var tipoUsuario = await context.TipoUsuario.FirstOrDefaultAsync(tu => tu.Nombre.ToLower() == nombre.ToLower() && !tu.IsDeleted);

            if (tipoUsuario == null)
            {
                return NotFound("Tipo de usuario no encontrado o ha sido eliminado.");
            }

            return Ok(tipoUsuario);
        }

        // POST: api/TipoUsuario
        [HttpPost]
        public async Task<ActionResult<TipoUsuario>> PostTipoUsuario([FromBody] TipoUsuarioDto tipoUsuarioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validación de unicidad por nombre, considerando solo los no eliminados.
            var tipoUsuarioExiste = await context.TipoUsuario.AnyAsync(tu =>
                tu.Nombre.ToLower() == tipoUsuarioDto.Nombre.ToLower() && !tu.IsDeleted);

            if (tipoUsuarioExiste)
            {
                return BadRequest($"Ya existe un tipo de usuario llamado '{tipoUsuarioDto.Nombre}'.");
            }

            var tipoUsuario = new TipoUsuario
            {
                Nombre = tipoUsuarioDto.Nombre,
                IsDeleted = false
            };

            context.TipoUsuario.Add(tipoUsuario);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoUsuario", new { id = tipoUsuario.Id }, tipoUsuario);
        }

        // PUT: api/TipoUsuario/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoUsuario(int id, [FromBody] TipoUsuarioDto tipoUsuarioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoUsuario.FindAsync(id);
            if (tipoToUpdate == null || tipoToUpdate.IsDeleted)
            {
                return NotFound("Tipo de usuario no encontrado o ha sido eliminado.");
            }

            // Validación de duplicados para la actualización, excluyendo el tipo actual y los eliminados.
            var tipoDuplicado = await context.TipoUsuario.AnyAsync(tu =>
                tu.Nombre.ToLower() == tipoUsuarioDto.Nombre.ToLower() &&
                tu.Id != id &&
                !tu.IsDeleted);

            if (tipoDuplicado)
            {
                return BadRequest($"Ya existe otro tipo de usuario con el nombre '{tipoUsuarioDto.Nombre}'.");
            }

            tipoToUpdate.Nombre = tipoUsuarioDto.Nombre;
            context.Entry(tipoToUpdate).State = EntityState.Modified;
            context.Entry(tipoToUpdate).Property(tu => tu.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoUsuarioExists(id))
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

        // PUT: api/TipoUsuario/nombre/{nombre}
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutTipoUsuarioPorNombre(string nombre, [FromBody] TipoUsuarioDto tipoUsuarioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoUsuario.FirstOrDefaultAsync(tu => tu.Nombre.ToLower() == nombre.ToLower() && !tu.IsDeleted);
            if (tipoToUpdate == null)
            {
                return NotFound("Tipo de usuario no encontrado o ha sido eliminado.");
            }

            var tipoDuplicado = await context.TipoUsuario.AnyAsync(tu =>
                tu.Nombre.ToLower() == tipoUsuarioDto.Nombre.ToLower() &&
                tu.Id != tipoToUpdate.Id &&
                !tu.IsDeleted);

            if (tipoDuplicado)
            {
                return BadRequest($"Ya existe otro tipo de usuario con el nombre '{tipoUsuarioDto.Nombre}'.");
            }

            tipoToUpdate.Nombre = tipoUsuarioDto.Nombre;
            context.Entry(tipoToUpdate).State = EntityState.Modified;
            context.Entry(tipoToUpdate).Property(tu => tu.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoUsuarioExists(tipoToUpdate.Id))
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

        // PUT: api/TipoUsuario/restore/5
        [HttpPut("restore/{id}")]
        public async Task<IActionResult> RestoreTipoUsuario(int id)
        {
            var tipoUsuario = await context.TipoUsuario.FindAsync(id);

            if (tipoUsuario == null || !tipoUsuario.IsDeleted)
            {
                return NotFound("Tipo de usuario no encontrado o no ha sido eliminado.");
            }

            tipoUsuario.IsDeleted = false;
            context.Entry(tipoUsuario).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/TipoUsuario/restore/nombre/nombre_tipo_usuario
        [HttpPut("restore/nombre/{nombre}")]
        public async Task<IActionResult> RestoreTipoUsuarioPorNombre(string nombre)
        {
            var tipoUsuario = await context.TipoUsuario.FirstOrDefaultAsync(tu => tu.Nombre.ToLower() == nombre.ToLower());

            if (tipoUsuario == null || !tipoUsuario.IsDeleted)
            {
                return NotFound("Tipo de usuario no encontrado o no ha sido eliminado.");
            }

            tipoUsuario.IsDeleted = false;
            context.Entry(tipoUsuario).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/TipoUsuario/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoUsuario(int id)
        {
            var tipoUsuario = await context.TipoUsuario.FindAsync(id);
            if (tipoUsuario == null || tipoUsuario.IsDeleted)
            {
                return NotFound("Tipo de usuario no encontrado o ya ha sido eliminado.");
            }

            // Se marca el registro como eliminado.
            tipoUsuario.IsDeleted = true;
            context.Entry(tipoUsuario).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/TipoUsuario/nombre/nombre_tipo_usuario (Soft Delete)
        [HttpDelete("nombre/{nombre}")]
        public async Task<IActionResult> DeleteTipoUsuarioPorNombre(string nombre)
        {
            var tipoUsuario = await context.TipoUsuario.FirstOrDefaultAsync(tu => tu.Nombre.ToLower() == nombre.ToLower() && !tu.IsDeleted);
            if (tipoUsuario == null)
            {
                return NotFound("Tipo de usuario no encontrado o ya ha sido eliminado.");
            }

            tipoUsuario.IsDeleted = true;
            context.Entry(tipoUsuario).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool TipoUsuarioExists(int id)
        {
            // Se verifica la existencia y que no esté eliminado.
            return context.TipoUsuario.Any(e => e.Id == id && !e.IsDeleted);
        }

        public class TipoUsuarioDto
        {
            [Required(ErrorMessage = "El nombre del tipo de usuario es obligatorio.")]
            [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres.")]
            public string Nombre { get; set; }
        }
    }
}
