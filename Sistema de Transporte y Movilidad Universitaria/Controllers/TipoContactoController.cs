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
    public class TipoContactoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TipoContactoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/TipoContacto (Solo activos)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoContacto>>> GetTiposContacto()
        {
            // Solo devuelve los tipos de contacto que no han sido eliminados lógicamente.
            return Ok(await context.TipoContacto.Where(tc => !tc.IsDeleted).ToListAsync());
        }

        // GET: api/TipoContacto/all (Todos, incluyendo borrados)
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<TipoContacto>>> GetAllTiposContacto()
        {
            // Devuelve todos los tipos de contacto, incluyendo los eliminados lógicamente.
            return Ok(await context.TipoContacto.ToListAsync());
        }

        // GET: api/TipoContacto/5 (Solo activos)
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoContacto>> GetTipoContacto(int id)
        {
            var tipoContacto = await context.TipoContacto.FirstOrDefaultAsync(tc => tc.Id == id && !tc.IsDeleted);

            if (tipoContacto == null)
            {
                return NotFound("No se encontro el tipo de contacto.");
            }

            return Ok(tipoContacto);
        }

        // GET: api/TipoContacto/all/5 (Todos, incluyendo borrados)
        [HttpGet("all/{id}")]
        public async Task<ActionResult<TipoContacto>> GetTipoContactoAll(int id)
        {
            var tipoContacto = await context.TipoContacto.FindAsync(id);

            if (tipoContacto == null)
            {
                return NotFound("No se encontro el tipo de contacto.");
            }

            return Ok(tipoContacto);
        }

        // GET: api/TipoContacto/nombre/Correo electronico (Solo activos)
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<TipoContacto>> GetTipoContactoPorNombre(string nombre)
        {
            var tipoContacto = await context.TipoContacto
                                             .FirstOrDefaultAsync(tc => tc.Nombre.ToLower() == nombre.ToLower() && !tc.IsDeleted);

            if (tipoContacto == null)
            {
                return NotFound($"No se encontro el tipo de contacto con el nombre '{nombre}'.");
            }

            return Ok(tipoContacto);
        }

        // GET: api/TipoContacto/nombre/all/Correo electronico (Todos, incluyendo borrados)
        [HttpGet("nombre/all/{nombre}")]
        public async Task<ActionResult<TipoContacto>> GetTipoContactoPorNombreAll(string nombre)
        {
            var tipoContacto = await context.TipoContacto
                                             .FirstOrDefaultAsync(tc => tc.Nombre.ToLower() == nombre.ToLower());

            if (tipoContacto == null)
            {
                return NotFound($"No se encontro el tipo de contacto con el nombre '{nombre}'.");
            }

            return Ok(tipoContacto);
        }

        // POST: api/TipoContacto
        [HttpPost]
        public async Task<ActionResult<TipoContacto>> PostTipoContacto([FromBody] TipoContacto tipoContacto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validación de unicidad: revisa si ya existe un tipo de contacto con el mismo nombre y no está eliminado.
            var tipoContactoExiste = await context.TipoContacto.AnyAsync(tc =>
                tc.Nombre.ToLower() == tipoContacto.Nombre.ToLower() &&
                !tc.IsDeleted);

            if (tipoContactoExiste)
            {
                return Conflict($"Ya existe un tipo de contacto llamado '{tipoContacto.Nombre}'.");
            }

            tipoContacto.IsDeleted = false;
            context.TipoContacto.Add(tipoContacto);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTipoContacto", new { id = tipoContacto.Id }, tipoContacto);
        }

        // PUT: api/TipoContacto/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoContacto(int id, [FromBody] TipoContacto tipoContacto)
        {
            if (id != tipoContacto.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoContacto.FirstOrDefaultAsync(tc => tc.Id == id && !tc.IsDeleted);
            if (tipoToUpdate == null)
            {
                return NotFound("No se encontro el tipo de contacto.");
            }

            // Validación de duplicados para la actualización, excluyendo el registro actual.
            var tipoDuplicado = await context.TipoContacto.AnyAsync(tc =>
                tc.Nombre.ToLower() == tipoContacto.Nombre.ToLower() &&
                tc.Id != id &&
                !tc.IsDeleted);

            if (tipoDuplicado)
            {
                return Conflict($"Ya existe otro tipo de contacto con el nombre '{tipoContacto.Nombre}'.");
            }

            tipoToUpdate.Nombre = tipoContacto.Nombre;
            context.Entry(tipoToUpdate).State = EntityState.Modified;
            context.Entry(tipoToUpdate).Property(tc => tc.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.TipoContacto.AnyAsync(e => e.Id == id && !e.IsDeleted))
                {
                    return NotFound("No se encontro el tipo de contacto para actualizar.");
                }
                else
                {
                    throw;
                }
            }
            return NoContent();
        }

        // PUT: api/TipoContacto/nombre/NombreDelTipoDeContactoAActualizar
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutTipoContactoPorNombre(string nombre, [FromBody] TipoContacto tipoContacto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoToUpdate = await context.TipoContacto.FirstOrDefaultAsync(tc => tc.Nombre.ToLower() == nombre.ToLower() && !tc.IsDeleted);
            if (tipoToUpdate == null)
            {
                return NotFound($"No se encontró el tipo de contacto con el nombre '{nombre}'.");
            }

            // Validación de duplicados para la actualización, excluyendo el registro actual.
            var tipoDuplicado = await context.TipoContacto.AnyAsync(tc =>
                tc.Nombre.ToLower() == tipoContacto.Nombre.ToLower() &&
                tc.Id != tipoToUpdate.Id &&
                !tc.IsDeleted);

            if (tipoDuplicado)
            {
                return Conflict($"Ya existe otro tipo de contacto con el nombre '{tipoContacto.Nombre}'.");
            }

            tipoToUpdate.Nombre = tipoContacto.Nombre;
            context.Entry(tipoToUpdate).State = EntityState.Modified;
            context.Entry(tipoToUpdate).Property(tc => tc.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.TipoContacto.AnyAsync(e => e.Id == tipoToUpdate.Id && !e.IsDeleted))
                {
                    return NotFound("No se encontró el tipo de contacto para actualizar.");
                }
                else
                {
                    throw;
                }
            }
            return NoContent();
        }

        // DELETE: api/TipoContacto/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoContacto(int id)
        {
            var tipoContacto = await context.TipoContacto.FindAsync(id);
            if (tipoContacto == null || tipoContacto.IsDeleted)
            {
                return NotFound("No se encontro el tipo de contacto.");
            }

            // Realiza un borrado lógico en lugar de uno físico.
            tipoContacto.IsDeleted = true;
            context.Entry(tipoContacto).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }
        // DELETE: api/TipoContacto/nombre/NombreDelTipoDeContactoABorrar
        [HttpDelete("nombre/{nombre}")]
        public async Task<IActionResult> DeleteTipoContactoPorNombre(string nombre)
        {
            var tipoContacto = await context.TipoContacto.FirstOrDefaultAsync(tc => tc.Nombre.ToLower() == nombre.ToLower() && !tc.IsDeleted);
            if (tipoContacto == null)
            {
                return NotFound($"No se encontró el tipo de contacto con el nombre '{nombre}'.");
            }

            tipoContacto.IsDeleted = true;
            context.Entry(tipoContacto).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }
    }
}
