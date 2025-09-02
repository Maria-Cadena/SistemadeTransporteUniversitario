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
    public class CampusController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CampusController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Campus
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Campus>>> GetCampus()
        {
            // Se filtran los resultados para mostrar solo los campus no eliminados.
            return Ok(await context.Campus.Where(c => !c.IsDeleted).ToListAsync());
        }

        // GET: api/Campus/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Campus>>> GetAllCampus()
        {
            // Devuelve todos los campus, incluyendo los eliminados lógicamente.
            return Ok(await context.Campus.ToListAsync());
        }

        // GET: api/Campus/deleted
        [HttpGet("deleted")]
        public async Task<ActionResult<IEnumerable<Campus>>> GetDeletedCampus()
        {
            // Devuelve solo los campus que han sido eliminados lógicamente.
            return Ok(await context.Campus.Where(c => c.IsDeleted).ToListAsync());
        }

        // GET: api/Campus/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Campus>> GetCampus(int id)
        {
            var campus = await context.Campus.FindAsync(id);

            // Se verifica si el campus existe y no ha sido eliminado.
            if (campus == null || campus.IsDeleted)
            {
                return NotFound("Campus no encontrado o ha sido eliminado.");
            }

            return Ok(campus);
        }

        // GET: api/Campus/nombre/nombre_campus
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<Campus>> GetCampusPorNombre(string nombre)
        {
            var campus = await context.Campus.FirstOrDefaultAsync(c => c.Nombre.ToLower() == nombre.ToLower() && !c.IsDeleted);

            if (campus == null)
            {
                return NotFound("Campus no encontrado o ha sido eliminado.");
            }

            return Ok(campus);
        }

        // GET: api/Campus/universidad/5
        [HttpGet("universidad/{idUniversidad}")]
        public async Task<ActionResult<IEnumerable<Campus>>> GetCampusPorUniversidad(int idUniversidad)
        {
            var universidadExiste = await context.Universidad.AnyAsync(u => u.Id == idUniversidad && !u.IsDeleted);
            if (!universidadExiste)
            {
                return NotFound($"La universidad con ID '{idUniversidad}' no existe o ha sido eliminada.");
            }

            var campusPorUniversidad = await context.Campus
                .Where(c => c.IdUniversidad == idUniversidad && !c.IsDeleted)
                .ToListAsync();

            if (!campusPorUniversidad.Any())
            {
                return NotFound($"No se encontraron campus para la universidad con ID '{idUniversidad}'.");
            }

            return Ok(campusPorUniversidad);
        }

        // GET: api/Campus/tipocampus/5
        [HttpGet("tipocampus/{idTipoCampus}")]
        public async Task<ActionResult<IEnumerable<Campus>>> GetCampusPorTipoCampus(int idTipoCampus)
        {
            var tipoCampusExiste = await context.TipoCampus.AnyAsync(tc => tc.Id == idTipoCampus && !tc.IsDeleted);
            if (!tipoCampusExiste)
            {
                return NotFound($"El tipo de campus con ID '{idTipoCampus}' no existe o ha sido eliminado.");
            }

            var campusPorTipo = await context.Campus
                .Where(c => c.IdTipoCampus == idTipoCampus && !c.IsDeleted)
                .ToListAsync();

            if (!campusPorTipo.Any())
            {
                return NotFound($"No se encontraron campus para el tipo de campus con ID '{idTipoCampus}'.");
            }

            return Ok(campusPorTipo);
        }

        // GET: api/Campus/universidad/1/tipocampus/2
        [HttpGet("universidad/{idUniversidad}/tipocampus/{idTipoCampus}")]
        public async Task<ActionResult<IEnumerable<Campus>>> GetCampusPorUniversidadYTipo(int idUniversidad, int idTipoCampus)
        {
            var universidadExiste = await context.Universidad.AnyAsync(u => u.Id == idUniversidad && !u.IsDeleted);
            if (!universidadExiste)
            {
                return NotFound($"La universidad con ID '{idUniversidad}' no existe o ha sido eliminada.");
            }

            var tipoCampusExiste = await context.TipoCampus.AnyAsync(tc => tc.Id == idTipoCampus && !tc.IsDeleted);
            if (!tipoCampusExiste)
            {
                return NotFound($"El tipo de campus con ID '{idTipoCampus}' no existe o ha sido eliminado.");
            }

            var campusFiltrados = await context.Campus
                .Where(c => c.IdUniversidad == idUniversidad && c.IdTipoCampus == idTipoCampus && !c.IsDeleted)
                .ToListAsync();

            if (!campusFiltrados.Any())
            {
                return NotFound("No se encontraron campus que coincidan con ambos criterios de búsqueda.");
            }

            return Ok(campusFiltrados);
        }

        // POST: api/Campus
        [HttpPost]
        public async Task<ActionResult<Campus>> PostCampus([FromBody] CampusDto campusDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validar la existencia de la Universidad.
            var universidadExiste = await context.Universidad.AnyAsync(u => u.Id == campusDto.IdUniversidad);
            if (!universidadExiste)
            {
                return BadRequest($"La universidad con ID '{campusDto.IdUniversidad}' no existe.");
            }

            // Validar la existencia del TipoCampus (si se especifica).
            if (campusDto.IdTipoCampus.HasValue)
            {
                var tipoCampusExiste = await context.TipoCampus.AnyAsync(tc => tc.Id == campusDto.IdTipoCampus);
                if (!tipoCampusExiste)
                {
                    return BadRequest($"El tipo de campus con ID '{campusDto.IdTipoCampus}' no existe.");
                }
            }

            // Validación de unicidad por nombre del campus, considerando solo los no eliminados.
            var campusExiste = await context.Campus.AnyAsync(c =>
                c.Nombre.ToLower() == campusDto.Nombre.ToLower() &&
                !c.IsDeleted);

            if (campusExiste)
            {
                return BadRequest($"Ya existe un campus llamado '{campusDto.Nombre}'.");
            }

            var campus = new Campus
            {
                Nombre = campusDto.Nombre,
                IdUniversidad = campusDto.IdUniversidad,
                IdTipoCampus = campusDto.IdTipoCampus,
                IsDeleted = false
            };

            context.Campus.Add(campus);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCampus", new { id = campus.Id }, campus);
        }

        // PUT: api/Campus/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCampus(int id, [FromBody] Campus campus)
        {
            if (id != campus.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var campusToUpdate = await context.Campus.FindAsync(id);
            if (campusToUpdate == null || campusToUpdate.IsDeleted)
            {
                return NotFound("Campus no encontrado o ha sido eliminado.");
            }

            // Validar la existencia de las entidades relacionadas si se cambian.
            var universidadExiste = await context.Universidad.AnyAsync(u => u.Id == campus.IdUniversidad && !u.IsDeleted);
            if (!universidadExiste)
            {
                return BadRequest($"La universidad con ID '{campus.IdUniversidad}' no existe o ha sido eliminada.");
            }

            if (campus.IdTipoCampus.HasValue)
            {
                var tipoCampusExiste = await context.TipoCampus.AnyAsync(tc => tc.Id == campus.IdTipoCampus && !tc.IsDeleted);
                if (!tipoCampusExiste)
                {
                    return BadRequest($"El tipo de campus con ID '{campus.IdTipoCampus}' no existe o ha sido eliminado.");
                }
            }

            // Validación de duplicados para la actualización, excluyendo el campus actual y los eliminados.
            var campusDuplicado = await context.Campus.AnyAsync(c =>
                c.Nombre.ToLower() == campus.Nombre.ToLower() &&
                c.Id != id &&
                !c.IsDeleted);

            if (campusDuplicado)
            {
                return BadRequest($"Ya existe otro campus con el nombre '{campus.Nombre}'.");
            }

            context.Entry(campusToUpdate).CurrentValues.SetValues(campus);
            // Se asegura de no sobrescribir el estado de IsDeleted.
            context.Entry(campusToUpdate).Property(c => c.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CampusExists(id))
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

        // PUT: api/Campus/nombre/{nombre}
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutCampusPorNombre(string nombre, [FromBody] Campus campus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var campusToUpdate = await context.Campus.FirstOrDefaultAsync(c => c.Nombre.ToLower() == nombre.ToLower() && !c.IsDeleted);
            if (campusToUpdate == null)
            {
                return NotFound("Campus no encontrado o ha sido eliminado.");
            }

            // Validar la existencia de las entidades relacionadas si se cambian.
            var universidadExiste = await context.Universidad.AnyAsync(u => u.Id == campus.IdUniversidad && !u.IsDeleted);
            if (!universidadExiste)
            {
                return BadRequest($"La universidad con ID '{campus.IdUniversidad}' no existe o ha sido eliminada.");
            }

            if (campus.IdTipoCampus.HasValue)
            {
                var tipoCampusExiste = await context.TipoCampus.AnyAsync(tc => tc.Id == campus.IdTipoCampus && !tc.IsDeleted);
                if (!tipoCampusExiste)
                {
                    return BadRequest($"El tipo de campus con ID '{campus.IdTipoCampus}' no existe o ha sido eliminado.");
                }
            }

            // Validación de duplicados para la actualización, excluyendo el campus actual y los eliminados.
            var campusDuplicado = await context.Campus.AnyAsync(c =>
                c.Nombre.ToLower() == campus.Nombre.ToLower() &&
                c.Id != campusToUpdate.Id &&
                !c.IsDeleted);

            if (campusDuplicado)
            {
                return BadRequest($"Ya existe otro campus con el nombre '{campus.Nombre}'.");
            }

            context.Entry(campusToUpdate).CurrentValues.SetValues(campus);
            context.Entry(campusToUpdate).Property(c => c.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CampusExists(campusToUpdate.Id))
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

        // PUT: api/Campus/restore/5
        [HttpPut("restore/{id}")]
        public async Task<IActionResult> RestoreCampus(int id)
        {
            var campus = await context.Campus.FindAsync(id);

            if (campus == null || !campus.IsDeleted)
            {
                return NotFound("Campus no encontrado o no ha sido eliminado.");
            }

            campus.IsDeleted = false;
            context.Entry(campus).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/Campus/restore/nombre/nombre_campus
        [HttpPut("restore/nombre/{nombre}")]
        public async Task<IActionResult> RestoreCampusPorNombre(string nombre)
        {
            var campus = await context.Campus.FirstOrDefaultAsync(c => c.Nombre.ToLower() == nombre.ToLower());

            if (campus == null || !campus.IsDeleted)
            {
                return NotFound("Campus no encontrado o no ha sido eliminado.");
            }

            campus.IsDeleted = false;
            context.Entry(campus).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Campus/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCampus(int id)
        {
            var campus = await context.Campus.FindAsync(id);
            if (campus == null || campus.IsDeleted)
            {
                return NotFound("Campus no encontrado o ya ha sido eliminado.");
            }

            // Se marca el registro como eliminado.
            campus.IsDeleted = true;
            context.Entry(campus).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Campus/nombre/nombre_campus (Soft Delete)
        [HttpDelete("nombre/{nombre}")]
        public async Task<IActionResult> DeleteCampusPorNombre(string nombre)
        {
            var campus = await context.Campus.FirstOrDefaultAsync(c => c.Nombre.ToLower() == nombre.ToLower() && !c.IsDeleted);
            if (campus == null)
            {
                return NotFound("Campus no encontrado o ya ha sido eliminado.");
            }

            campus.IsDeleted = true;
            context.Entry(campus).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool CampusExists(int id)
        {
            // Se verifica la existencia y que no esté eliminado.
            return context.Campus.Any(e => e.Id == id && !e.IsDeleted);
        }

        public class CampusDto
        {
            [Required(ErrorMessage = "El nombre del campus es obligatorio.")]
            [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre del campus debe tener entre 3 y 100 caracteres.")]
            public string Nombre { get; set; } = string.Empty;

            [Required(ErrorMessage = "El Id de la universidad es obligatorio.")]
            public int IdUniversidad { get; set; }

            public int? IdTipoCampus { get; set; }
        }
    }
}
