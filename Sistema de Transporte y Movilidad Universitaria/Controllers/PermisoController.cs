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
    public class PermisoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public PermisoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }


        // GET: api/Permiso
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Permiso>>> GetPermisos()
        {
            // Se filtran los resultados para mostrar solo los permisos no eliminados.
            return Ok(await context.Permiso.Where(p => !p.IsDeleted).ToListAsync());
        }

        // GET: api/Permiso/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Permiso>>> GetAllPermisos()
        {
            // Devuelve todos los permisos, incluyendo los eliminados lógicamente.
            return Ok(await context.Permiso.ToListAsync());
        }

        // GET: api/Permiso/deleted
        [HttpGet("deleted")]
        public async Task<ActionResult<IEnumerable<Permiso>>> GetDeletedPermisos()
        {
            // Devuelve solo los permisos que han sido eliminados lógicamente.
            return Ok(await context.Permiso.Where(p => p.IsDeleted).ToListAsync());
        }

        // GET: api/Permiso/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Permiso>> GetPermiso(int id)
        {
            var permiso = await context.Permiso.FindAsync(id);

            // Se verifica si el permiso existe y no ha sido eliminado.
            if (permiso == null || permiso.IsDeleted)
            {
                return NotFound("Permiso no encontrado o ha sido eliminado.");
            }

            return Ok(permiso);
        }

        // GET: api/Permiso/nombre/nombre_permiso
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<Permiso>> GetPermisoPorNombre(string nombre)
        {
            var permiso = await context.Permiso.FirstOrDefaultAsync(p => p.Nombre.ToLower() == nombre.ToLower() && !p.IsDeleted);

            if (permiso == null)
            {
                return NotFound("Permiso no encontrado o ha sido eliminado.");
            }

            return Ok(permiso);
        }

        // POST: api/Permiso
        [HttpPost]
        public async Task<ActionResult<Permiso>> PostPermiso([FromBody] PermisoDto permisoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validación de unicidad por nombre, considerando solo los no eliminados.
            var permisoExiste = await context.Permiso.AnyAsync(p =>
                p.Nombre.ToLower() == permisoDto.Nombre.ToLower() && !p.IsDeleted);

            if (permisoExiste)
            {
                return BadRequest($"Ya existe un permiso llamado '{permisoDto.Nombre}'.");
            }

            var permiso = new Permiso
            {
                Nombre = permisoDto.Nombre,
                IsDeleted = false
            };

            context.Permiso.Add(permiso);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetPermiso", new { id = permiso.Id }, permiso);
        }

        // PUT: api/Permiso/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPermiso(int id, [FromBody] PermisoDto permisoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var permisoToUpdate = await context.Permiso.FindAsync(id);
            if (permisoToUpdate == null || permisoToUpdate.IsDeleted)
            {
                return NotFound("Permiso no encontrado o ha sido eliminado.");
            }

            // Validación de duplicados para la actualización, excluyendo el permiso actual y los eliminados.
            var permisoDuplicado = await context.Permiso.AnyAsync(p =>
                p.Nombre.ToLower() == permisoDto.Nombre.ToLower() &&
                p.Id != id &&
                !p.IsDeleted);

            if (permisoDuplicado)
            {
                return BadRequest($"Ya existe otro permiso con el nombre '{permisoDto.Nombre}'.");
            }

            permisoToUpdate.Nombre = permisoDto.Nombre;
            context.Entry(permisoToUpdate).State = EntityState.Modified;
            context.Entry(permisoToUpdate).Property(p => p.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PermisoExists(id))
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

        // PUT: api/Permiso/nombre/{nombre}
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutPermisoPorNombre(string nombre, [FromBody] PermisoDto permisoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var permisoToUpdate = await context.Permiso.FirstOrDefaultAsync(p => p.Nombre.ToLower() == nombre.ToLower() && !p.IsDeleted);
            if (permisoToUpdate == null)
            {
                return NotFound("Permiso no encontrado o ha sido eliminado.");
            }

            var permisoDuplicado = await context.Permiso.AnyAsync(p =>
                p.Nombre.ToLower() == permisoDto.Nombre.ToLower() &&
                p.Id != permisoToUpdate.Id &&
                !p.IsDeleted);

            if (permisoDuplicado)
            {
                return BadRequest($"Ya existe otro permiso con el nombre '{permisoDto.Nombre}'.");
            }

            permisoToUpdate.Nombre = permisoDto.Nombre;
            context.Entry(permisoToUpdate).State = EntityState.Modified;
            context.Entry(permisoToUpdate).Property(p => p.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PermisoExists(permisoToUpdate.Id))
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

        // PUT: api/Permiso/restore/5
        [HttpPut("restore/{id}")]
        public async Task<IActionResult> RestorePermiso(int id)
        {
            var permiso = await context.Permiso.FindAsync(id);

            if (permiso == null || !permiso.IsDeleted)
            {
                return NotFound("Permiso no encontrado o no ha sido eliminado.");
            }

            permiso.IsDeleted = false;
            context.Entry(permiso).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/Permiso/restore/nombre/nombre_permiso
        [HttpPut("restore/nombre/{nombre}")]
        public async Task<IActionResult> RestorePermisoPorNombre(string nombre)
        {
            var permiso = await context.Permiso.FirstOrDefaultAsync(p => p.Nombre.ToLower() == nombre.ToLower());

            if (permiso == null || !permiso.IsDeleted)
            {
                return NotFound("Permiso no encontrado o no ha sido eliminado.");
            }

            permiso.IsDeleted = false;
            context.Entry(permiso).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Permiso/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePermiso(int id)
        {
            var permiso = await context.Permiso.FindAsync(id);
            if (permiso == null || permiso.IsDeleted)
            {
                return NotFound("Permiso no encontrado o ya ha sido eliminado.");
            }

            // Se marca el registro como eliminado.
            permiso.IsDeleted = true;
            context.Entry(permiso).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Permiso/nombre/nombre_permiso (Soft Delete)
        [HttpDelete("nombre/{nombre}")]
        public async Task<IActionResult> DeletePermisoPorNombre(string nombre)
        {
            var permiso = await context.Permiso.FirstOrDefaultAsync(p => p.Nombre.ToLower() == nombre.ToLower() && !p.IsDeleted);
            if (permiso == null)
            {
                return NotFound("Permiso no encontrado o ya ha sido eliminado.");
            }

            permiso.IsDeleted = true;
            context.Entry(permiso).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool PermisoExists(int id)
        {
            // Se verifica la existencia y que no esté eliminado.
            return context.Permiso.Any(e => e.Id == id && !e.IsDeleted);
        }

        public class PermisoDto
        {
            [Required(ErrorMessage = "El nombre del permiso es obligatorio.")]
            [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre del permiso debe tener entre 3 y 100 caracteres.")]
            public string Nombre { get; set; }
        }
    }
}
