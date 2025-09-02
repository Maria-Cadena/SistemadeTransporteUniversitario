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
    public class DocumentoVehiculoController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public DocumentoVehiculoController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/DocumentoVehiculo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DocumentoVehiculo>>> GetDocumentosVehiculo()
        {
            return Ok(await context.DocumentoVehiculo.ToListAsync());
        }

        // GET: api/DocumentoVehiculo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DocumentoVehiculo>> GetDocumentoVehiculo(long id)
        {
            var documento = await context.DocumentoVehiculo.FindAsync(id);

            if (documento == null)
            {
                return NotFound("Documento de vehículo no encontrado.");
            }

            return Ok(documento);
        }

        // GET: api/DocumentoVehiculo/vehiculo/1
        [HttpGet("vehiculo/{idVehiculo}")]
        public async Task<ActionResult<IEnumerable<DocumentoVehiculo>>> GetDocumentosPorVehiculo(int idVehiculo)
        {
            var documentos = await context.DocumentoVehiculo
                                           .Where(d => d.IdVehiculo == idVehiculo)
                                           .ToListAsync();

            if (!documentos.Any())
            {
                return NotFound($"No se encontraron documentos para el vehículo con ID '{idVehiculo}'.");
            }

            return Ok(documentos);
        }

        // POST: api/DocumentoVehiculo
        [HttpPost]
        public async Task<ActionResult<DocumentoVehiculo>> PostDocumentoVehiculo([FromBody] DocumentoVehiculo documentoVehiculo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var vehiculoExiste = await context.Vehiculo.AnyAsync(v => v.Id == documentoVehiculo.IdVehiculo);
            if (!vehiculoExiste)
            {
                return BadRequest($"El vehículo con ID '{documentoVehiculo.IdVehiculo}' no existe.");
            }

            var documentoExiste = await context.DocumentoVehiculo.AnyAsync(d =>
                d.IdVehiculo == documentoVehiculo.IdVehiculo &&
                d.TipoDocumento.ToLower() == documentoVehiculo.TipoDocumento.ToLower());

            if (documentoExiste)
            {
                return BadRequest($"Ya existe un documento de tipo '{documentoVehiculo.TipoDocumento}' para este vehículo.");
            }

            context.DocumentoVehiculo.Add(documentoVehiculo);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetDocumentoVehiculo", new { id = documentoVehiculo.Id }, documentoVehiculo);
        }

        // PUT: api/DocumentoVehiculo/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDocumentoVehiculo(long id, [FromBody] DocumentoVehiculo documentoVehiculo)
        {
            if (id != documentoVehiculo.Id)
            {
                return BadRequest("El ID del documento no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var documentoToUpdate = await context.DocumentoVehiculo.FindAsync(id);
            if (documentoToUpdate == null)
            {
                return NotFound("Documento de vehículo no encontrado.");
            }

            if (documentoToUpdate.IdVehiculo != documentoVehiculo.IdVehiculo)
            {
                var vehiculoExiste = await context.Vehiculo.AnyAsync(v => v.Id == documentoVehiculo.IdVehiculo);
                if (!vehiculoExiste)
                {
                    return BadRequest($"El vehículo con ID '{documentoVehiculo.IdVehiculo}' no existe.");
                }
            }

            var documentoDuplicado = await context.DocumentoVehiculo.AnyAsync(d =>
                d.IdVehiculo == documentoVehiculo.IdVehiculo &&
                d.TipoDocumento.ToLower() == documentoVehiculo.TipoDocumento.ToLower() &&
                d.Id != id);

            if (documentoDuplicado)
            {
                return BadRequest($"Ya existe otro documento de tipo '{documentoVehiculo.TipoDocumento}' para este vehículo.");
            }

            context.Entry(documentoToUpdate).CurrentValues.SetValues(documentoVehiculo);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.DocumentoVehiculo.AnyAsync(e => e.Id == id))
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
