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
    public class TarifaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public TarifaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tarifa>>> GetTarifasActivas()
        {
            return Ok(await context.Tarifa.Where(t => !t.IsDeleted).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tarifa>> GetTarifa(int id)
        {
            var tarifa = await context.Tarifa
                .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);

            if (tarifa == null)
            {
                return NotFound("La tarifa no se encontro o ha sido eliminada.");
            }

            return Ok(tarifa);
        }

        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<Tarifa>> GetTarifaPorNombre(string nombre)
        {
            var tarifa = await context.Tarifa
                .FirstOrDefaultAsync(t => t.Nombre.ToLower() == nombre.ToLower() && !t.IsDeleted);

            if (tarifa == null)
            {
                return NotFound($"No se encontro una tarifa activa con el nombre '{nombre}'.");
            }

            return Ok(tarifa);
        }

        [HttpGet("zona/{idZona}")]
        public async Task<ActionResult<IEnumerable<Tarifa>>> GetTarifasPorZona(int idZona)
        {
            var tarifas = await context.Tarifa
                .Where(t => t.IdZona == idZona && !t.IsDeleted)
                .ToListAsync();

            if (!tarifas.Any())
            {
                return NotFound($"No se encontraron tarifas activas para la zona con ID '{idZona}'.");
            }

            return Ok(tarifas);
        }

        [HttpGet("admin/todos")]
        public async Task<ActionResult<IEnumerable<Tarifa>>> GetTodasLasTarifas()
        {
            return Ok(await context.Tarifa.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<Tarifa>> PostTarifa([FromBody] Tarifa tarifa)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreExiste = await context.Tarifa.AnyAsync(t => t.Nombre.ToLower() == tarifa.Nombre.ToLower() && !t.IsDeleted);
            if (nombreExiste)
            {
                return Conflict($"Ya existe una tarifa con el nombre '{tarifa.Nombre}'.");
            }

            if (tarifa.IdZona.HasValue && !await context.ZonaTarifaria.AnyAsync(zt => zt.Id == tarifa.IdZona.Value))
            {
                return BadRequest($"La zona tarifaria con ID '{tarifa.IdZona.Value}' no existe.");
            }

            context.Tarifa.Add(tarifa);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetTarifa", new { id = tarifa.Id }, tarifa);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTarifa(int id, [FromBody] Tarifa tarifa)
        {
            if (id != tarifa.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tarifaToUpdate = await context.Tarifa.FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
            if (tarifaToUpdate == null)
            {
                return NotFound("La tarifa no se encontro o ya ha sido eliminada.");
            }

            var nombreDuplicado = await context.Tarifa.AnyAsync(t => t.Nombre.ToLower() == tarifa.Nombre.ToLower() && t.Id != id && !t.IsDeleted);
            if (nombreDuplicado)
            {
                return Conflict($"Ya existe otra tarifa activa con el nombre '{tarifa.Nombre}'.");
            }

            if (tarifa.IdZona.HasValue && !await context.ZonaTarifaria.AnyAsync(zt => zt.Id == tarifa.IdZona.Value))
            {
                return BadRequest($"La zona tarifaria con ID '{tarifa.IdZona.Value}' no existe.");
            }

            tarifaToUpdate.Nombre = tarifa.Nombre;
            tarifaToUpdate.Monto = tarifa.Monto;
            tarifaToUpdate.IdZona = tarifa.IdZona;
            context.Entry(tarifaToUpdate).State = EntityState.Modified;
            context.Entry(tarifaToUpdate).Property(t => t.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TarifaExists(id))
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
        public async Task<IActionResult> DeleteTarifa(int id)
        {
            var tarifa = await context.Tarifa.FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
            if (tarifa == null)
            {
                return NotFound("La tarifa no se encontro o ya ha sido eliminada.");
            }

            tarifa.IsDeleted = true;
            context.Entry(tarifa).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool TarifaExists(int id)
        {
            return context.Tarifa.Any(e => e.Id == id && !e.IsDeleted);
        }
    }
}
