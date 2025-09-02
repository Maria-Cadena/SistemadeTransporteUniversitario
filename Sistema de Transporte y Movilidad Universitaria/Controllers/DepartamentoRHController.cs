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
    public class DepartamentoRHController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public DepartamentoRHController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartamentoRH>>> GetDepartamentosRHActivos()
        {
            return Ok(await context.DepartamentoRH.Where(d => !d.IsDeleted).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DepartamentoRH>> GetDepartamentoRH(int id)
        {
            var departamento = await context.DepartamentoRH.FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);

            if (departamento == null)
            {
                return NotFound("El departamento no se encontró o ha sido eliminado.");
            }

            return Ok(departamento);
        }

        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<DepartamentoRH>> GetDepartamentoRHPorNombre(string nombre)
        {
            var departamento = await context.DepartamentoRH.FirstOrDefaultAsync(d => d.Nombre.ToLower() == nombre.ToLower() && !d.IsDeleted);

            if (departamento == null)
            {
                return NotFound($"No se encontró un departamento activo con el nombre '{nombre}'.");
            }

            return Ok(departamento);
        }

        [HttpGet("admin/todos")]
        public async Task<ActionResult<IEnumerable<DepartamentoRH>>> GetTodosLosDepartamentosRH()
        {
            return Ok(await context.DepartamentoRH.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<DepartamentoRH>> PostDepartamentoRH([FromBody] DepartamentoRHDto departamentoRHDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.DepartamentoRH.AnyAsync(d => d.Nombre.ToLower() == departamentoRHDto.Nombre.ToLower() && !d.IsDeleted);
            if (nombreExiste)
            {
                return Conflict($"Ya existe un departamento activo con el nombre '{departamentoRHDto.Nombre}'.");
            }

            var departamentoRH = new DepartamentoRH
            {
                Nombre = departamentoRHDto.Nombre,
                IsDeleted = false 
            };

            context.DepartamentoRH.Add(departamentoRH);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetDepartamentoRH", new { id = departamentoRH.Id }, departamentoRH);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutDepartamentoRH(int id, [FromBody] DepartamentoRH departamentoRH)
        {
            if (id != departamentoRH.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var departamentoToUpdate = await context.DepartamentoRH.FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);
            if (departamentoToUpdate == null)
            {
                return NotFound("El departamento no se encontró o ya ha sido eliminado.");
            }

            var nombreDuplicado = await context.DepartamentoRH.AnyAsync(d => d.Nombre.ToLower() == departamentoRH.Nombre.ToLower() && d.Id != id && !d.IsDeleted);
            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otro departamento activo con el nombre '{departamentoRH.Nombre}'.");
            }

            departamentoToUpdate.Nombre = departamentoRH.Nombre;
            context.Entry(departamentoToUpdate).State = EntityState.Modified;
            context.Entry(departamentoToUpdate).Property(d => d.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DepartamentoRHExists(id))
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
        public async Task<IActionResult> DeleteDepartamentoRH(int id)
        {
            var departamento = await context.DepartamentoRH.FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);
            if (departamento == null)
            {
                return NotFound("El departamento no se encontró o ya ha sido eliminado.");
            }

            departamento.IsDeleted = true;
            context.Entry(departamento).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool DepartamentoRHExists(int id)
        {
            return context.DepartamentoRH.Any(e => e.Id == id && !e.IsDeleted);
        }
        public class DepartamentoRHDto
        {
            [Required(ErrorMessage = "El nombre del departamento es obligatorio.")]
            [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
            public string Nombre { get; set; }
        }
    }
}
