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
    public class DescuentoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public DescuentoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Descuento
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Descuento>>> GetDescuentos()
        {
            return Ok(await context.Descuento.ToListAsync());
        }

        // GET: api/Descuento/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Descuento>> GetDescuento(int id)
        {
            var descuento = await context.Descuento.FindAsync(id);

            if (descuento == null)
            {
                return NotFound("No se encontro el descuento.");
            }

            return Ok(descuento);
        }

        // GET: api/Descuento/codigo/ESTUDIANTE50
        [HttpGet("codigo/{codigo}")]
        public async Task<ActionResult<Descuento>> GetDescuentoPorCodigo(string codigo)
        {
            var descuento = await context.Descuento
                                          .FirstOrDefaultAsync(d => d.Codigo.ToLower() == codigo.ToLower());

            if (descuento == null)
            {
                return NotFound($"No se encontro el descuento con el código '{codigo}'.");
            }

            return Ok(descuento);
        }

        // POST: api/Descuento
        [HttpPost]
        public async Task<ActionResult<Descuento>> PostDescuento([FromBody] Descuento descuento)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoDescuentoExiste = await context.TipoDescuento.AnyAsync(td => td.Id == descuento.IdTipoDescuento);
            if (!tipoDescuentoExiste)
            {
                return BadRequest($"No se encontro el tipo de descuento con el ID '{descuento.IdTipoDescuento}'.");
            }

            var codigoExiste = await context.Descuento.AnyAsync(d => d.Codigo.ToLower() == descuento.Codigo.ToLower());
            if (codigoExiste)
            {
                return BadRequest("Ya existe un descuento con el mismo código.");
            }

            if (descuento.FechaInicio.HasValue && descuento.FechaFin.HasValue && descuento.FechaInicio > descuento.FechaFin)
            {
                return BadRequest("La fecha de inicio no puede ser posterior a la fecha de fin.");
            }

            context.Descuento.Add(descuento);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetDescuento", new { id = descuento.Id }, descuento);
        }

        // PUT: api/Descuento/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDescuento(int id, [FromBody] Descuento descuento)
        {
            if (id != descuento.Id)
            {
                return BadRequest("El ID del descuento no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var descuentoToUpdate = await context.Descuento.FindAsync(id);
            if (descuentoToUpdate == null)
            {
                return NotFound("No se encontro el descuento.");
            }

            var tipoDescuentoExiste = await context.TipoDescuento.AnyAsync(td => td.Id == descuento.IdTipoDescuento);
            if (!tipoDescuentoExiste)
            {
                return BadRequest($"No se encontro el tipo de descuento con el ID '{descuento.IdTipoDescuento}'.");
            }

            var codigoDuplicado = await context.Descuento.AnyAsync(d => d.Codigo.ToLower() == descuento.Codigo.ToLower() && d.Id != id);
            if (codigoDuplicado)
            {
                return BadRequest("Ya existe otro descuento con el mismo código.");
            }

            if (descuento.FechaInicio.HasValue && descuento.FechaFin.HasValue && descuento.FechaInicio > descuento.FechaFin)
            {
                return BadRequest("La fecha de inicio no puede ser posterior a la fecha de fin.");
            }

            context.Entry(descuentoToUpdate).CurrentValues.SetValues(descuento);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Descuento.AnyAsync(e => e.Id == id))
                {
                    return NotFound("No se encontro el descuento para actualizar.");
                }
                else
                {
                    throw;
                }
            }
            return NoContent();
        }
    }
}
