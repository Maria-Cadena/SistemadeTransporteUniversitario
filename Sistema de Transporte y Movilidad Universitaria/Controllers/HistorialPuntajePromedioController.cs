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
    public class HistorialPuntajePromedioController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public HistorialPuntajePromedioController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        [HttpGet("entidad/{tipoEntidad}/{entidadId}")]
        public async Task<ActionResult<IEnumerable<HistorialPuntajePromedio>>> GetHistorialPorEntidad(string tipoEntidad, int entidadId)
        {
            var historial = await context.HistorialPuntajePromedio
                                          .Where(h => h.TipoResena.Nombre.ToLower() == tipoEntidad.ToLower() && h.EntidadId == entidadId)
                                          .OrderByDescending(h => h.FechaCalculo)
                                          .ToListAsync();

            if (!historial.Any())
            {
                return NotFound($"No se encontro historial para la entidad '{tipoEntidad}' con ID '{entidadId}'.");
            }

            return Ok(historial);
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<HistorialPuntajePromedio>>> GetTodoHistorial()
        {
            return Ok(await context.HistorialPuntajePromedio.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HistorialPuntajePromedio>> GetHistorialPuntajePromedio(long id)
        {
            var historial = await context.HistorialPuntajePromedio.FindAsync(id);

            if (historial == null)
            {
                return NotFound("No se encontro el registro de historial.");
            }

            return Ok(historial);
        }

        [HttpPost]
        public async Task<ActionResult<HistorialPuntajePromedio>> PostHistorialPuntajePromedio([FromBody] HistorialPuntajePromedio historialPuntajePromedio)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var registroExiste = await context.HistorialPuntajePromedio.AnyAsync(h =>
                h.TipoResena.Nombre.ToLower() == historialPuntajePromedio.TipoResena.Nombre.ToLower() &&
                h.EntidadId == historialPuntajePromedio.EntidadId &&
                h.FechaCalculo.Date == historialPuntajePromedio.FechaCalculo.Date);

            if (registroExiste)
            {
                return Conflict("Ya existe un registro para esta entidad en la fecha de calculo especificada.");
            }

            context.HistorialPuntajePromedio.Add(historialPuntajePromedio);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetHistorialPuntajePromedio", new { id = historialPuntajePromedio.Id }, historialPuntajePromedio);
        }

    }
}
