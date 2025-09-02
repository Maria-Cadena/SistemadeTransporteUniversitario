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
    public class OrdenMantenimientoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public OrdenMantenimientoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/OrdenMantenimiento
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrdenMantenimiento>>> GetOrdenesMantenimiento()
        {
            return Ok(await context.OrdenMantenimiento.ToListAsync());
        }

        // GET: api/OrdenMantenimiento/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrdenMantenimiento>> GetOrdenMantenimiento(long id)
        {
            var ordenMantenimiento = await context.OrdenMantenimiento.FindAsync(id);

            if (ordenMantenimiento == null)
            {
                return NotFound("Orden de mantenimiento no encontrada.");
            }

            return Ok(ordenMantenimiento);
        }

        // POST: api/OrdenMantenimiento
        [HttpPost]
        public async Task<ActionResult<OrdenMantenimiento>> PostOrdenMantenimiento([FromBody] OrdenMantenimiento ordenMantenimiento)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var vehiculoExiste = await context.Vehiculo.AnyAsync(v => v.Id == ordenMantenimiento.IdVehiculo);
            if (!vehiculoExiste)
            {
                return BadRequest($"El vehículo con ID '{ordenMantenimiento.IdVehiculo}' no existe.");
            }

            var tipoMantenimientoExiste = await context.TipoMantenimiento.AnyAsync(tm => tm.Id == ordenMantenimiento.IdTipoMantenimiento);
            if (!tipoMantenimientoExiste)
            {
                return BadRequest($"El tipo de mantenimiento con ID '{ordenMantenimiento.IdTipoMantenimiento}' no existe.");
            }

            if (ordenMantenimiento.IdProveedor.HasValue)
            {
                var proveedorExiste = await context.ProveedorMantenimiento.AnyAsync(p => p.Id == ordenMantenimiento.IdProveedor.Value);
                if (!proveedorExiste)
                {
                    return BadRequest($"El proveedor con ID '{ordenMantenimiento.IdProveedor.Value}' no existe.");
                }
            }

            if (ordenMantenimiento.FechaFin.HasValue && ordenMantenimiento.FechaFin.Value.Date < ordenMantenimiento.FechaInicio.Date)
            {
                return BadRequest("La fecha de finalización no puede ser anterior a la fecha de inicio.");
            }

            context.OrdenMantenimiento.Add(ordenMantenimiento);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetOrdenMantenimiento", new { id = ordenMantenimiento.Id }, ordenMantenimiento);
        }

        // PUT: api/OrdenMantenimiento/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrdenMantenimiento(long id, [FromBody] OrdenMantenimiento ordenMantenimiento)
        {
            if (id != ordenMantenimiento.Id)
            {
                return BadRequest("El ID de la orden de mantenimiento no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ordenToUpdate = await context.OrdenMantenimiento.FindAsync(id);
            if (ordenToUpdate == null)
            {
                return NotFound("Orden de mantenimiento no encontrada.");
            }

            if (ordenToUpdate.IdVehiculo != ordenMantenimiento.IdVehiculo)
            {
                var vehiculoExiste = await context.Vehiculo.AnyAsync(v => v.Id == ordenMantenimiento.IdVehiculo);
                if (!vehiculoExiste)
                {
                    return BadRequest($"El vehículo con ID '{ordenMantenimiento.IdVehiculo}' no existe.");
                }
            }

            if (ordenToUpdate.IdTipoMantenimiento != ordenMantenimiento.IdTipoMantenimiento)
            {
                var tipoMantenimientoExiste = await context.TipoMantenimiento.AnyAsync(tm => tm.Id == ordenMantenimiento.IdTipoMantenimiento);
                if (!tipoMantenimientoExiste)
                {
                    return BadRequest($"El tipo de mantenimiento con ID '{ordenMantenimiento.IdTipoMantenimiento}' no existe.");
                }
            }

            if (ordenMantenimiento.IdProveedor.HasValue && ordenToUpdate.IdProveedor != ordenMantenimiento.IdProveedor.Value)
            {
                var proveedorExiste = await context.ProveedorMantenimiento.AnyAsync(p => p.Id == ordenMantenimiento.IdProveedor.Value);
                if (!proveedorExiste)
                {
                    return BadRequest($"El proveedor con ID '{ordenMantenimiento.IdProveedor.Value}' no existe.");
                }
            }

            if (ordenMantenimiento.FechaFin.HasValue && ordenMantenimiento.FechaFin.Value.Date < ordenMantenimiento.FechaInicio.Date)
            {
                return BadRequest("La fecha de finalización no puede ser anterior a la fecha de inicio.");
            }

            context.Entry(ordenToUpdate).CurrentValues.SetValues(ordenMantenimiento);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.OrdenMantenimiento.AnyAsync(e => e.Id == id))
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

    }
}
