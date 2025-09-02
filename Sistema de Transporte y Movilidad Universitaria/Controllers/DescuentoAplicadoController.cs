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
    public class DescuentoAplicadoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public DescuentoAplicadoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/DescuentoAplicado
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DescuentoAplicado>>> GetDescuentosAplicados()
        {
            return Ok(await context.DescuentoAplicado.Where(da => !da.IsDeleted).ToListAsync());
        }

        // GET: api/DescuentoAplicado/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DescuentoAplicado>> GetDescuentoAplicado(long id)
        {
            var descuentoAplicado = await context.DescuentoAplicado.FirstOrDefaultAsync(da => da.Id == id && !da.IsDeleted);

            if (descuentoAplicado == null)
            {
                return NotFound("No se encontro el descuento aplicado.");
            }

            return Ok(descuentoAplicado);
        }

        // GET: api/DescuentoAplicado/reserva/5f1e18d0-23b9-4d64-9d10-3f41120a1c1d
        [HttpGet("reserva/{idReserva}")]
        public async Task<ActionResult<IEnumerable<DescuentoAplicado>>> GetDescuentosPorReserva(Guid idReserva)
        {
            var descuentos = await context.DescuentoAplicado
                                           .Where(da => da.IdReserva == idReserva && !da.IsDeleted)
                                           .ToListAsync();

            if (!descuentos.Any())
            {
                return NotFound($"No se encontraron descuentos aplicados para la reserva con ID '{idReserva}'.");
            }

            return Ok(descuentos);
        }

        // POST: api/DescuentoAplicado
        [HttpPost]
        public async Task<ActionResult<DescuentoAplicado>> PostDescuentoAplicado([FromBody] DescuentoAplicadoDto descuentoAplicadoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var reserva = await context.Reserva.FindAsync(descuentoAplicadoDto.IdReserva);
            if (reserva == null)
            {
                return BadRequest($"No se encontro la reserva con el ID '{descuentoAplicadoDto.IdReserva}'.");
            }

            if (reserva.Estado != "pendiente")
            {
                return BadRequest("No se pueden aplicar descuentos a una reserva que no está en estado 'pendiente'.");
            }

            var descuento = await context.Descuento.FindAsync(descuentoAplicadoDto.IdDescuento);
            if (descuento == null)
            {
                return BadRequest($"No se encontro el descuento con el ID '{descuentoAplicadoDto.IdDescuento}'.");
            }

            if ((descuento.FechaInicio.HasValue && descuento.FechaInicio > DateTime.Now) || (descuento.FechaFin.HasValue && descuento.FechaFin < DateTime.Now))
            {
                return BadRequest("El descuento no está activo en este momento.");
            }

            var descuentoYaAplicado = await context.DescuentoAplicado.AnyAsync(da => da.IdReserva == descuentoAplicadoDto.IdReserva && da.IdDescuento == descuentoAplicadoDto.IdDescuento && !da.IsDeleted);
            if (descuentoYaAplicado)
            {
                return Conflict("Este descuento ya ha sido aplicado a esta reserva.");
            }

            var descuentoAplicado = new DescuentoAplicado
            {
                IdReserva = descuentoAplicadoDto.IdReserva,
                IdDescuento = descuentoAplicadoDto.IdDescuento,
                MontoDescuento = descuento.Valor, 
                IsDeleted = false 
            };

            context.DescuentoAplicado.Add(descuentoAplicado);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetDescuentoAplicado", new { id = descuentoAplicado.Id }, descuentoAplicado);
        }
        // PUT: api/DescuentoAplicado/5
        // Esta operación no aplica para este modelo.
        [HttpPut("{id}")]
        public IActionResult PutDescuentoAplicado(long id)
        {
            return BadRequest("La actualización de un descuento aplicado no está permitida. Por favor, elimínelo y vuelva a aplicarlo si es necesario.");
        }

        // DELETE: api/DescuentoAplicado/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDescuentoAplicado(long id)
        {
            var descuentoAplicado = await context.DescuentoAplicado.FindAsync(id);
            if (descuentoAplicado == null || descuentoAplicado.IsDeleted)
            {
                return NotFound("No se encontro el descuento aplicado.");
            }

            // Realiza un borrado lógico, no físico.
            descuentoAplicado.IsDeleted = true;
            context.Entry(descuentoAplicado).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }
        public class DescuentoAplicadoDto
        {
            [Required(ErrorMessage = "La reserva es obligatoria.")]
            public Guid IdReserva { get; set; }

            [Required(ErrorMessage = "El descuento es obligatorio.")]
            public int IdDescuento { get; set; }
        }
    }
}
