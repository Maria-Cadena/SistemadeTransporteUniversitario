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
    public class RolController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RolController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Rol
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Rol>>> GetRoles()
        {
            // Se filtran los resultados para mostrar solo los roles no eliminados.
            return Ok(await context.Rol.Where(r => !r.IsDeleted).ToListAsync());
        }

        // GET: api/Rol/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Rol>>> GetAllRoles()
        {
            // Devuelve todos los roles, incluyendo los eliminados lógicamente.
            return Ok(await context.Rol.ToListAsync());
        }

        // GET: api/Rol/deleted
        [HttpGet("deleted")]
        public async Task<ActionResult<IEnumerable<Rol>>> GetDeletedRoles()
        {
            // Devuelve solo los roles que han sido eliminados lógicamente.
            return Ok(await context.Rol.Where(r => r.IsDeleted).ToListAsync());
        }

        // GET: api/Rol/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Rol>> GetRol(int id)
        {
            var rol = await context.Rol.FindAsync(id);

            // Se verifica si el rol existe y no ha sido eliminado.
            if (rol == null || rol.IsDeleted)
            {
                return NotFound("Rol no encontrado o ha sido eliminado.");
            }

            return Ok(rol);
        }

        // GET: api/Rol/nombre/nombre_rol
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<Rol>> GetRolPorNombre(string nombre)
        {
            var rol = await context.Rol.FirstOrDefaultAsync(r => r.NombreRol.ToLower() == nombre.ToLower() && !r.IsDeleted);

            if (rol == null)
            {
                return NotFound("Rol no encontrado o ha sido eliminado.");
            }

            return Ok(rol);
        }

        // POST: api/Rol
        [HttpPost]
        public async Task<ActionResult<Rol>> PostRol([FromBody] RolDto rolDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validación de unicidad por nombre, considerando solo los no eliminados.
            var rolExiste = await context.Rol.AnyAsync(r =>
                r.NombreRol.ToLower() == rolDto.NombreRol.ToLower() && !r.IsDeleted);

            if (rolExiste)
            {
                return BadRequest($"Ya existe un rol llamado '{rolDto.NombreRol}'.");
            }

            var rol = new Rol
            {
                NombreRol = rolDto.NombreRol,
                IsDeleted = false
            };

            context.Rol.Add(rol);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRol", new { id = rol.Id }, rol);
        }

        // PUT: api/Rol/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRol(int id, [FromBody] RolDto rolDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var rolToUpdate = await context.Rol.FindAsync(id);
            if (rolToUpdate == null || rolToUpdate.IsDeleted)
            {
                return NotFound("Rol no encontrado o ha sido eliminado.");
            }

            // Validación de duplicados para la actualización, excluyendo el rol actual y los eliminados.
            var rolDuplicado = await context.Rol.AnyAsync(r =>
                r.NombreRol.ToLower() == rolDto.NombreRol.ToLower() &&
                r.Id != id &&
                !r.IsDeleted);

            if (rolDuplicado)
            {
                return BadRequest($"Ya existe otro rol con el nombre '{rolDto.NombreRol}'.");
            }

            rolToUpdate.NombreRol = rolDto.NombreRol;
            context.Entry(rolToUpdate).State = EntityState.Modified;
            context.Entry(rolToUpdate).Property(r => r.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RolExists(id))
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

        // PUT: api/Rol/nombre/{nombre}
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutRolPorNombre(string nombre, [FromBody] RolDto rolDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var rolToUpdate = await context.Rol.FirstOrDefaultAsync(r => r.NombreRol.ToLower() == nombre.ToLower() && !r.IsDeleted);
            if (rolToUpdate == null)
            {
                return NotFound("Rol no encontrado o ha sido eliminado.");
            }

            var rolDuplicado = await context.Rol.AnyAsync(r =>
                r.NombreRol.ToLower() == rolDto.NombreRol.ToLower() &&
                r.Id != rolToUpdate.Id &&
                !r.IsDeleted);

            if (rolDuplicado)
            {
                return BadRequest($"Ya existe otro rol con el nombre '{rolDto.NombreRol}'.");
            }

            rolToUpdate.NombreRol = rolDto.NombreRol;
            context.Entry(rolToUpdate).State = EntityState.Modified;
            context.Entry(rolToUpdate).Property(r => r.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RolExists(rolToUpdate.Id))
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

        // PUT: api/Rol/restore/5
        [HttpPut("restore/{id}")]
        public async Task<IActionResult> RestoreRol(int id)
        {
            var rol = await context.Rol.FindAsync(id);

            if (rol == null || !rol.IsDeleted)
            {
                return NotFound("Rol no encontrado o no ha sido eliminado.");
            }

            rol.IsDeleted = false;
            context.Entry(rol).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/Rol/restore/nombre/nombre_rol
        [HttpPut("restore/nombre/{nombre}")]
        public async Task<IActionResult> RestoreRolPorNombre(string nombre)
        {
            var rol = await context.Rol.FirstOrDefaultAsync(r => r.NombreRol.ToLower() == nombre.ToLower());

            if (rol == null || !rol.IsDeleted)
            {
                return NotFound("Rol no encontrado o no ha sido eliminado.");
            }

            rol.IsDeleted = false;
            context.Entry(rol).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Rol/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRol(int id)
        {
            var rol = await context.Rol.FindAsync(id);
            if (rol == null || rol.IsDeleted)
            {
                return NotFound("Rol no encontrado o ya ha sido eliminado.");
            }

            // Se marca el registro como eliminado.
            rol.IsDeleted = true;
            context.Entry(rol).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Rol/nombre/nombre_rol (Soft Delete)
        [HttpDelete("nombre/{nombre}")]
        public async Task<IActionResult> DeleteRolPorNombre(string nombre)
        {
            var rol = await context.Rol.FirstOrDefaultAsync(r => r.NombreRol.ToLower() == nombre.ToLower() && !r.IsDeleted);
            if (rol == null)
            {
                return NotFound("Rol no encontrado o ya ha sido eliminado.");
            }

            rol.IsDeleted = true;
            context.Entry(rol).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool RolExists(int id)
        {
            // Se verifica la existencia y que no esté eliminado.
            return context.Rol.Any(e => e.Id == id && !e.IsDeleted);
        }

        public class RolDto
        {
            [Required(ErrorMessage = "El nombre del rol es obligatorio.")]
            [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre del rol debe tener entre 3 y 50 caracteres.")]
            public string NombreRol { get; set; }
        }
    }
}
