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
    public class ModeloVehiculoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ModeloVehiculoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/ModeloVehiculo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ModeloVehiculo>>> GetModelosVehiculo()
        {
            return Ok(await context.ModeloVehiculo.ToListAsync());
        }

        // GET: api/ModeloVehiculo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ModeloVehiculo>> GetModeloVehiculo(int id)
        {
            var modeloVehiculo = await context.ModeloVehiculo.FindAsync(id);

            if (modeloVehiculo == null)
            {
                return NotFound("Modelo de vehículo no encontrado.");
            }

            return Ok(modeloVehiculo);
        }

        // POST: api/ModeloVehiculo
        [HttpPost]
        public async Task<ActionResult<ModeloVehiculo>> PostModeloVehiculo([FromBody] ModeloVehiculo modeloVehiculo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var fabricanteExiste = await context.FabricanteVehiculo.AnyAsync(f => f.Id == modeloVehiculo.IdFabricante);
            if (!fabricanteExiste)
            {
                return BadRequest($"El fabricante con ID '{modeloVehiculo.IdFabricante}' no existe.");
            }

            var modeloExiste = await context.ModeloVehiculo.AnyAsync(mv =>
                mv.Nombre.ToLower() == modeloVehiculo.Nombre.ToLower() &&
                mv.IdFabricante == modeloVehiculo.IdFabricante);

            if (modeloExiste)
            {
                return BadRequest("Ya existe un modelo con este nombre para el fabricante especificado.");
            }

            context.ModeloVehiculo.Add(modeloVehiculo);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetModeloVehiculo", new { id = modeloVehiculo.Id }, modeloVehiculo);
        }

        // PUT: api/ModeloVehiculo/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutModeloVehiculo(int id, [FromBody] ModeloVehiculo modeloVehiculo)
        {
            if (id != modeloVehiculo.Id)
            {
                return BadRequest("El ID del modelo no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var modeloToUpdate = await context.ModeloVehiculo.FindAsync(id);
            if (modeloToUpdate == null)
            {
                return NotFound("Modelo de vehículo no encontrado.");
            }

            if (modeloToUpdate.IdFabricante != modeloVehiculo.IdFabricante)
            {
                var fabricanteExiste = await context.FabricanteVehiculo.AnyAsync(f => f.Id == modeloVehiculo.IdFabricante);
                if (!fabricanteExiste)
                {
                    return BadRequest($"El fabricante con ID '{modeloVehiculo.IdFabricante}' no existe.");
                }
            }

            var modeloDuplicado = await context.ModeloVehiculo.AnyAsync(mv =>
                mv.Nombre.ToLower() == modeloVehiculo.Nombre.ToLower() &&
                mv.IdFabricante == modeloVehiculo.IdFabricante &&
                mv.Id != id);

            if (modeloDuplicado)
            {
                return BadRequest("Ya existe otro modelo con este nombre para el fabricante especificado.");
            }

            context.Entry(modeloToUpdate).CurrentValues.SetValues(modeloVehiculo);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.ModeloVehiculo.AnyAsync(e => e.Id == id))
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
