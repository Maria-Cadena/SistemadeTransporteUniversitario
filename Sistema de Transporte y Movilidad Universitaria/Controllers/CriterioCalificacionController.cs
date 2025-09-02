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
    public class CriterioCalificacionController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CriterioCalificacionController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CriterioCalificacion>>> GetCriteriosActivos()
        {
            return Ok(await context.CriterioCalificacion.Where(cc => !cc.IsDeleted).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CriterioCalificacion>> GetCriterio(int id)
        {
            var criterio = await context.CriterioCalificacion
                                         .FirstOrDefaultAsync(cc => cc.Id == id && !cc.IsDeleted);

            if (criterio == null)
            {
                return NotFound("El criterio de calificacion no se encontro o ha sido eliminado.");
            }

            return Ok(criterio);
        }

        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<CriterioCalificacion>> GetCriterioPorNombre(string nombre)
        {
            var criterio = await context.CriterioCalificacion
                                         .FirstOrDefaultAsync(cc => cc.Nombre.ToLower() == nombre.ToLower() && !cc.IsDeleted);

            if (criterio == null)
            {
                return NotFound($"No se encontro un criterio activo con el nombre '{nombre}'.");
            }

            return Ok(criterio);
        }


        [HttpGet("admin/todos")]
        public async Task<ActionResult<IEnumerable<CriterioCalificacion>>> GetTodosLosCriterios()
        {
            return Ok(await context.CriterioCalificacion.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<CriterioCalificacion>> PostCriterioCalificacion([FromBody] CriterioCalificacionDto criterioCalificacionDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.CriterioCalificacion.AnyAsync(cc =>
                cc.Nombre.ToLower() == criterioCalificacionDto.Nombre.ToLower() && !cc.IsDeleted);

            if (nombreExiste)
            {
                return Conflict($"Ya existe un criterio de calificacion activo con el nombre '{criterioCalificacionDto.Nombre}'.");
            }
            var criterioCalificacion = new CriterioCalificacion
            {
                Nombre = criterioCalificacionDto.Nombre,
                IsDeleted = false 
            };

            context.CriterioCalificacion.Add(criterioCalificacion);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCriterio", new { id = criterioCalificacion.Id }, criterioCalificacion);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCriterioCalificacion(int id, [FromBody] CriterioCalificacion criterioCalificacion)
        {
            if (id != criterioCalificacion.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var criterioToUpdate = await context.CriterioCalificacion.FirstOrDefaultAsync(cc => cc.Id == id && !cc.IsDeleted);
            if (criterioToUpdate == null)
            {
                return NotFound("El criterio de calificacion no se encontro o ya ha sido eliminado.");
            }

            var nombreDuplicado = await context.CriterioCalificacion.AnyAsync(cc =>
                cc.Nombre.ToLower() == criterioCalificacion.Nombre.ToLower() &&
                cc.Id != id &&
                !cc.IsDeleted);

            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otro criterio de calificacion con el nombre '{criterioCalificacion.Nombre}'.");
            }

            criterioToUpdate.Nombre = criterioCalificacion.Nombre;
            context.Entry(criterioToUpdate).State = EntityState.Modified;
            context.Entry(criterioToUpdate).Property(cc => cc.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CriterioCalificacionExists(id))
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCriterioCalificacion(int id)
        {
            var criterio = await context.CriterioCalificacion.FirstOrDefaultAsync(cc => cc.Id == id && !cc.IsDeleted);
            if (criterio == null)
            {
                return NotFound("El criterio de calificacion no se encontro o ya ha sido eliminado.");
            }

            criterio.IsDeleted = true;
            context.Entry(criterio).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool CriterioCalificacionExists(int id)
        {
            return context.CriterioCalificacion.Any(e => e.Id == id && !e.IsDeleted);
        }
        public class CriterioCalificacionDto
        {
            [Required(ErrorMessage = "El nombre del criterio es obligatorio.")]
            [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
            public string Nombre { get; set; } = string.Empty;
        }
    }
}
