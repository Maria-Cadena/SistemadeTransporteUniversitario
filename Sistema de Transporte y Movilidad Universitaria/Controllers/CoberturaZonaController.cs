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
    public class CoberturaZonaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public CoberturaZonaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/CoberturaZona (Solo activos)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CoberturaZona>>> GetCoberturaZonas()
        {
            return Ok(await context.CoberturaZona.Where(cz => !cz.IsDeleted).ToListAsync());
        }

        // GET: api/CoberturaZona/all (Todos, incluyendo borrados)
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<CoberturaZona>>> GetAllCoberturaZonas()
        {
            return Ok(await context.CoberturaZona.ToListAsync());
        }

        // GET: api/CoberturaZona/deleted (Solo borrados)
        [HttpGet("deleted")]
        public async Task<ActionResult<IEnumerable<CoberturaZona>>> GetDeletedCoberturaZonas()
        {
            return Ok(await context.CoberturaZona.Where(cz => cz.IsDeleted).ToListAsync());
        }

        // GET: api/CoberturaZona/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CoberturaZona>> GetCoberturaZona(int id)
        {
            var coberturaZona = await context.CoberturaZona.FirstOrDefaultAsync(cz => cz.Id == id && !cz.IsDeleted);

            if (coberturaZona == null)
            {
                return NotFound("Relación de cobertura de zona no encontrada o ha sido eliminada.");
            }

            return Ok(coberturaZona);
        }

        // GET: api/CoberturaZona/all/5
        [HttpGet("all/{id}")]
        public async Task<ActionResult<CoberturaZona>> GetCoberturaZonaAll(int id)
        {
            var coberturaZona = await context.CoberturaZona.FindAsync(id);

            if (coberturaZona == null)
            {
                return NotFound("Relación de cobertura de zona no encontrada.");
            }

            return Ok(coberturaZona);
        }

        // GET: api/CoberturaZona/zona/1/municipio/1 (obtiene una relación específica)
        [HttpGet("zona/{idZonaGeografica}/municipio/{idMunicipio}")]
        public async Task<ActionResult<CoberturaZona>> GetCoberturaZonaPorLlaves(int idZonaGeografica, int idMunicipio)
        {
            var coberturaZona = await context.CoberturaZona.FirstOrDefaultAsync(cz =>
                cz.IdZonaGeografica == idZonaGeografica &&
                cz.IdMunicipio == idMunicipio &&
                !cz.IsDeleted);

            if (coberturaZona == null)
            {
                return NotFound("La relación de cobertura de zona no existe o ha sido eliminada.");
            }

            return Ok(coberturaZona);
        }

        // GET: api/CoberturaZona/all/zona/1/municipio/1 (obtiene una relación específica, incluyendo borrados)
        [HttpGet("all/zona/{idZonaGeografica}/municipio/{idMunicipio}")]
        public async Task<ActionResult<CoberturaZona>> GetCoberturaZonaPorLlavesAll(int idZonaGeografica, int idMunicipio)
        {
            var coberturaZona = await context.CoberturaZona.FirstOrDefaultAsync(cz =>
                cz.IdZonaGeografica == idZonaGeografica &&
                cz.IdMunicipio == idMunicipio);

            if (coberturaZona == null)
            {
                return NotFound("La relación de cobertura de zona no existe.");
            }

            return Ok(coberturaZona);
        }

        // POST: api/CoberturaZona
        [HttpPost]
        public async Task<ActionResult<CoberturaZona>> PostCoberturaZona([FromBody] CoberturaZonaDto coberturaZonaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var zonaGeograficaExiste = await context.ZonaGeografica.AnyAsync(z => z.Id == coberturaZonaDto.IdZonaGeografica && !z.IsDeleted);
            if (!zonaGeograficaExiste)
            {
                return BadRequest($"La zona geográfica con ID '{coberturaZonaDto.IdZonaGeografica}' no existe o ha sido eliminada.");
            }

            var municipioExiste = await context.Municipio.AnyAsync(m => m.Id == coberturaZonaDto.IdMunicipio && !m.IsDeleted);
            if (!municipioExiste)
            {
                return BadRequest($"El municipio con ID '{coberturaZonaDto.IdMunicipio}' no existe o ha sido eliminado.");
            }

            var relacionExiste = await context.CoberturaZona.AnyAsync(cz =>
                cz.IdZonaGeografica == coberturaZonaDto.IdZonaGeografica &&
                cz.IdMunicipio == coberturaZonaDto.IdMunicipio);

            if (relacionExiste)
            {
                var relacionExistente = await context.CoberturaZona.FirstOrDefaultAsync(cz =>
                    cz.IdZonaGeografica == coberturaZonaDto.IdZonaGeografica &&
                    cz.IdMunicipio == coberturaZonaDto.IdMunicipio);

                if (relacionExistente.IsDeleted)
                {
                    relacionExistente.IsDeleted = false;
                    relacionExistente.FechaEliminacion = null;
                    context.Entry(relacionExistente).State = EntityState.Modified;
                    await context.SaveChangesAsync();
                    return Ok(relacionExistente);
                }
                else
                {
                    return BadRequest($"La relación entre la zona geográfica '{coberturaZonaDto.IdZonaGeografica}' y el municipio '{coberturaZonaDto.IdMunicipio}' ya existe.");
                }
            }

            var coberturaZona = new CoberturaZona
            {
                IdZonaGeografica = coberturaZonaDto.IdZonaGeografica,
                IdMunicipio = coberturaZonaDto.IdMunicipio,
                IsDeleted = false,
                FechaEliminacion = null
            };

            context.CoberturaZona.Add(coberturaZona);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCoberturaZona", new { id = coberturaZona.Id }, coberturaZona);
        }

        // PUT: api/CoberturaZona/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCoberturaZona(int id, [FromBody] CoberturaZona coberturaZona)
        {
            if (id != coberturaZona.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var coberturaToUpdate = await context.CoberturaZona.FirstOrDefaultAsync(cz => cz.Id == id && !cz.IsDeleted);
            if (coberturaToUpdate == null)
            {
                return NotFound("Relación de cobertura de zona no encontrada o ha sido eliminada.");
            }

            var zonaGeograficaExiste = await context.ZonaGeografica.AnyAsync(z => z.Id == coberturaZona.IdZonaGeografica && !z.IsDeleted);
            if (!zonaGeograficaExiste)
            {
                return BadRequest($"La zona geográfica con ID '{coberturaZona.IdZonaGeografica}' no existe o ha sido eliminada.");
            }

            var municipioExiste = await context.Municipio.AnyAsync(m => m.Id == coberturaZona.IdMunicipio && !m.IsDeleted);
            if (!municipioExiste)
            {
                return BadRequest($"El municipio con ID '{coberturaZona.IdMunicipio}' no existe o ha sido eliminado.");
            }

            var relacionDuplicada = await context.CoberturaZona.AnyAsync(cz =>
                cz.IdZonaGeografica == coberturaZona.IdZonaGeografica &&
                cz.IdMunicipio == coberturaZona.IdMunicipio &&
                cz.Id != id &&
                !cz.IsDeleted);

            if (relacionDuplicada)
            {
                return BadRequest($"La relación entre la zona geográfica '{coberturaZona.IdZonaGeografica}' y el municipio '{coberturaZona.IdMunicipio}' ya existe.");
            }

            coberturaToUpdate.IdZonaGeografica = coberturaZona.IdZonaGeografica;
            coberturaToUpdate.IdMunicipio = coberturaZona.IdMunicipio;

            context.Entry(coberturaToUpdate).State = EntityState.Modified;
            context.Entry(coberturaToUpdate).Property(cz => cz.IsDeleted).IsModified = false;
            context.Entry(coberturaToUpdate).Property(cz => cz.FechaEliminacion).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CoberturaZonaExists(id))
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

        // PUT: api/CoberturaZona/zona/{idZonaGeografica}/municipio/{idMunicipio} (Actualiza una relación activa por sus claves)
        [HttpPut("zona/{idZonaGeografica}/municipio/{idMunicipio}")]
        public async Task<IActionResult> PutCoberturaZonaPorLlaves(int idZonaGeografica, int idMunicipio, [FromBody] CoberturaZonaDto coberturaZonaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var coberturaToUpdate = await context.CoberturaZona.FirstOrDefaultAsync(cz =>
                cz.IdZonaGeografica == idZonaGeografica &&
                cz.IdMunicipio == idMunicipio &&
                !cz.IsDeleted);

            if (coberturaToUpdate == null)
            {
                return NotFound("Relación de cobertura de zona no encontrada o ha sido eliminada.");
            }

            var nuevaZonaGeograficaExiste = await context.ZonaGeografica.AnyAsync(z => z.Id == coberturaZonaDto.IdZonaGeografica && !z.IsDeleted);
            if (!nuevaZonaGeograficaExiste)
            {
                return BadRequest($"La zona geográfica con ID '{coberturaZonaDto.IdZonaGeografica}' no existe o ha sido eliminada.");
            }

            var nuevoMunicipioExiste = await context.Municipio.AnyAsync(m => m.Id == coberturaZonaDto.IdMunicipio && !m.IsDeleted);
            if (!nuevoMunicipioExiste)
            {
                return BadRequest($"El municipio con ID '{coberturaZonaDto.IdMunicipio}' no existe o ha sido eliminado.");
            }

            // Verifica si la nueva combinación de claves ya existe para otra relación
            var relacionDuplicada = await context.CoberturaZona.AnyAsync(cz =>
                cz.IdZonaGeografica == coberturaZonaDto.IdZonaGeografica &&
                cz.IdMunicipio == coberturaZonaDto.IdMunicipio &&
                cz.Id != coberturaToUpdate.Id &&
                !cz.IsDeleted);

            if (relacionDuplicada)
            {
                return BadRequest($"La relación entre la zona geográfica '{coberturaZonaDto.IdZonaGeografica}' y el municipio '{coberturaZonaDto.IdMunicipio}' ya existe.");
            }

            coberturaToUpdate.IdZonaGeografica = coberturaZonaDto.IdZonaGeografica;
            coberturaToUpdate.IdMunicipio = coberturaZonaDto.IdMunicipio;

            context.Entry(coberturaToUpdate).State = EntityState.Modified;
            context.Entry(coberturaToUpdate).Property(cz => cz.IsDeleted).IsModified = false;
            context.Entry(coberturaToUpdate).Property(cz => cz.FechaEliminacion).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CoberturaZonaExists(coberturaToUpdate.Id))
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

        // PUT: api/CoberturaZona/zona/{idZonaGeografica}/municipio/{idMunicipio}/all (Reestablece una relación borrada por sus claves)
        [HttpPut("zona/{idZonaGeografica}/municipio/{idMunicipio}/all")]
        public async Task<IActionResult> RestoreCoberturaZonaPorLlaves(int idZonaGeografica, int idMunicipio)
        {
            var coberturaToUpdate = await context.CoberturaZona.FirstOrDefaultAsync(cz =>
                cz.IdZonaGeografica == idZonaGeografica &&
                cz.IdMunicipio == idMunicipio);

            if (coberturaToUpdate == null)
            {
                return NotFound("Relación de cobertura de zona no encontrada.");
            }

            if (!coberturaToUpdate.IsDeleted)
            {
                return BadRequest("La relación de cobertura de zona no está eliminada.");
            }

            coberturaToUpdate.IsDeleted = false;
            coberturaToUpdate.FechaEliminacion = null;

            context.Entry(coberturaToUpdate).State = EntityState.Modified;
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CoberturaZonaExistsAll(coberturaToUpdate.Id))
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

        // DELETE: api/CoberturaZona/5 (Borrado logico)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCoberturaZona(int id)
        {
            var coberturaZona = await context.CoberturaZona.FirstOrDefaultAsync(cz => cz.Id == id && !cz.IsDeleted);
            if (coberturaZona == null)
            {
                return NotFound("Relación de cobertura de zona no encontrada o ya ha sido eliminada.");
            }

            coberturaZona.IsDeleted = true;
            coberturaZona.FechaEliminacion = DateTime.Now;
            context.Entry(coberturaZona).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool CoberturaZonaExists(int id)
        {
            return context.CoberturaZona.Any(e => e.Id == id && !e.IsDeleted);
        }

        private bool CoberturaZonaExistsAll(int id)
        {
            return context.CoberturaZona.Any(e => e.Id == id);
        }

        public class CoberturaZonaDto
        {
            [Required]
            public int IdZonaGeografica { get; set; }

            [Required]
            public int IdMunicipio { get; set; }
        }
    }
}
