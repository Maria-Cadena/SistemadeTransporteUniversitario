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
    public class RolPermisoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public RolPermisoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/RolPermiso
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RolPermiso>>> GetRolesPermisos()
        {
            return Ok(await context.RolPermiso.ToListAsync());
        }

        // GET: api/RolPermiso/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RolPermiso>> GetRolPermiso(int id)
        {
            var rolPermiso = await context.RolPermiso.FindAsync(id);

            if (rolPermiso == null)
            {
                return NotFound("Asignación de rol-permiso no encontrada.");
            }

            return Ok(rolPermiso);
        }

        // POST: api/RolPermiso
        [HttpPost]
        public async Task<ActionResult<RolPermiso>> PostRolPermiso([FromBody] RolPermiso rolPermiso)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validar la existencia de ambas entidades.
            var rolExiste = await context.Rol.AnyAsync(r => r.Id == rolPermiso.IdRol);
            if (!rolExiste)
            {
                return BadRequest($"El rol con ID '{rolPermiso.IdRol}' no existe.");
            }

            var permisoExiste = await context.Permiso.AnyAsync(p => p.Id == rolPermiso.IdPermiso);
            if (!permisoExiste)
            {
                return BadRequest($"El permiso con ID '{rolPermiso.IdPermiso}' no existe.");
            }

            // Validar unicidad de la relación. Se previene la misma combinación.
            var relacionExiste = await context.RolPermiso.AnyAsync(rp =>
                rp.IdRol == rolPermiso.IdRol &&
                rp.IdPermiso == rolPermiso.IdPermiso);

            if (relacionExiste)
            {
                return BadRequest($"La asignación de permiso '{rolPermiso.IdPermiso}' al rol '{rolPermiso.IdRol}' ya existe.");
            }

            // Se asegura que el ID sea generado por la base de datos.
            rolPermiso.Id = 0;
            context.RolPermiso.Add(rolPermiso);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetRolPermiso", new { id = rolPermiso.Id }, rolPermiso);
        }

        // PUT: api/RolPermiso/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRolPermiso(int id, [FromBody] RolPermiso rolPermiso)
        {
            if (id != rolPermiso.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var rolPermisoToUpdate = await context.RolPermiso.FindAsync(id);
            if (rolPermisoToUpdate == null)
            {
                return NotFound("Asignación de rol-permiso no encontrada.");
            }

            // Validar la existencia de las entidades relacionadas si se cambian.
            var rolExiste = await context.Rol.AnyAsync(r => r.Id == rolPermiso.IdRol);
            if (!rolExiste)
            {
                return BadRequest($"El rol con ID '{rolPermiso.IdRol}' no existe.");
            }

            var permisoExiste = await context.Permiso.AnyAsync(p => p.Id == rolPermiso.IdPermiso);
            if (!permisoExiste)
            {
                return BadRequest($"El permiso con ID '{rolPermiso.IdPermiso}' no existe.");
            }

            // Validar unicidad de la relación para la actualización.
            var relacionDuplicada = await context.RolPermiso.AnyAsync(rp =>
                rp.IdRol == rolPermiso.IdRol &&
                rp.IdPermiso == rolPermiso.IdPermiso &&
                rp.Id != id);

            if (relacionDuplicada)
            {
                return BadRequest($"La asignación de permiso '{rolPermiso.IdPermiso}' al rol '{rolPermiso.IdRol}' ya existe.");
            }

            context.Entry(rolPermisoToUpdate).CurrentValues.SetValues(rolPermiso);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RolPermisoExists(id))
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

        private bool RolPermisoExists(int id)
        {
            return context.RolPermiso.Any(e => e.Id == id);
        }
    }
}
