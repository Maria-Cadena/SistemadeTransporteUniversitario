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
    public class UniversidadController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public UniversidadController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/Universidad (Solo activos)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Universidad>>> GetUniversidades()
        {
            return Ok(await context.Universidad.Where(u => !u.IsDeleted).ToListAsync());
        }

        // GET: api/Universidad/all (Todos, incluyendo borrados)
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Universidad>>> GetAllUniversidades()
        {
            return Ok(await context.Universidad.ToListAsync());
        }

        // GET: api/Universidad/deleted (Solo borrados)
        [HttpGet("deleted")]
        public async Task<ActionResult<IEnumerable<Universidad>>> GetDeletedUniversidades()
        {
            return Ok(await context.Universidad.Where(u => u.IsDeleted).ToListAsync());
        }

        // GET: api/Universidad/verificado (Verificados y no borrados)
        [HttpGet("verificado")]
        public async Task<ActionResult<IEnumerable<Universidad>>> GetUniversidadesVerificadas()
        {
            return Ok(await context.Universidad.Where(u => u.EsVerificado && !u.IsDeleted).ToListAsync());
        }

        // GET: api/Universidad/noVerificado (No verificados y no borrados)
        [HttpGet("noVerificado")]
        public async Task<ActionResult<IEnumerable<Universidad>>> GetUniversidadesNoVerificadas()
        {
            return Ok(await context.Universidad.Where(u => !u.EsVerificado && !u.IsDeleted).ToListAsync());
        }

        // GET: api/Universidad/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Universidad>> GetUniversidad(int id)
        {
            var universidad = await context.Universidad.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);

            if (universidad == null)
            {
                return NotFound("Universidad no encontrada o ha sido borrada.");
            }

            return Ok(universidad);
        }

        // GET: api/Universidad/all/5
        [HttpGet("all/{id}")]
        public async Task<ActionResult<Universidad>> GetUniversidadAll(int id)
        {
            var universidad = await context.Universidad.FindAsync(id);

            if (universidad == null)
            {
                return NotFound("Universidad no encontrada.");
            }

            return Ok(universidad);
        }

        // GET: api/Universidad/nombre/UAGRM (Activos)
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<IEnumerable<Universidad>>> GetUniversidadesPorNombre(string nombre)
        {
            var universidades = await context.Universidad.Where(u => u.Nombre.ToLower().Contains(nombre.ToLower()) && !u.IsDeleted).ToListAsync();
            if (!universidades.Any())
            {
                return NotFound($"No se encontraron universidades con el nombre '{nombre}'.");
            }
            return Ok(universidades);
        }

        // GET: api/Universidad/nombre/all/UAGRM (Todos)
        [HttpGet("nombre/all/{nombre}")]
        public async Task<ActionResult<IEnumerable<Universidad>>> GetUniversidadesPorNombreAll(string nombre)
        {
            var universidades = await context.Universidad.Where(u => u.Nombre.ToLower().Contains(nombre.ToLower())).ToListAsync();
            if (!universidades.Any())
            {
                return NotFound($"No se encontraron universidades con el nombre '{nombre}'.");
            }
            return Ok(universidades);
        }

        // GET: api/Universidad/nombre/verificado/UAGRM
        [HttpGet("nombre/verificado/{nombre}")]
        public async Task<ActionResult<IEnumerable<Universidad>>> GetUniversidadesVerificadasPorNombre(string nombre)
        {
            var universidades = await context.Universidad.Where(u => u.Nombre.ToLower().Contains(nombre.ToLower()) && u.EsVerificado && !u.IsDeleted).ToListAsync();
            if (!universidades.Any())
            {
                return NotFound($"No se encontraron universidades verificadas con el nombre '{nombre}'.");
            }
            return Ok(universidades);
        }

        // GET: api/Universidad/nombre/noVerificado/UAGRM
        [HttpGet("nombre/noVerificado/{nombre}")]
        public async Task<ActionResult<IEnumerable<Universidad>>> GetUniversidadesNoVerificadasPorNombre(string nombre)
        {
            var universidades = await context.Universidad.Where(u => u.Nombre.ToLower().Contains(nombre.ToLower()) && !u.EsVerificado && !u.IsDeleted).ToListAsync();
            if (!universidades.Any())
            {
                return NotFound($"No se encontraron universidades no verificadas con el nombre '{nombre}'.");
            }
            return Ok(universidades);
        }

        // GET: api/Universidad/acronimo/UMSA (Activos)
        [HttpGet("acronimo/{acronimo}")]
        public async Task<ActionResult<Universidad>> GetUniversidadPorAcronimo(string acronimo)
        {
            var universidad = await context.Universidad.FirstOrDefaultAsync(u => u.Acronimo.ToLower() == acronimo.ToLower() && !u.IsDeleted);
            if (universidad == null)
            {
                return NotFound($"No se encontró la universidad con el acrónimo '{acronimo}' o ha sido borrada.");
            }
            return Ok(universidad);
        }

        // GET: api/Universidad/acronimo/all/UMSA (Todos)
        [HttpGet("acronimo/all/{acronimo}")]
        public async Task<ActionResult<Universidad>> GetUniversidadPorAcronimoAll(string acronimo)
        {
            var universidad = await context.Universidad.FirstOrDefaultAsync(u => u.Acronimo.ToLower() == acronimo.ToLower());
            if (universidad == null)
            {
                return NotFound($"No se encontró la universidad con el acrónimo '{acronimo}'.");
            }
            return Ok(universidad);
        }

        // GET: api/Universidad/acronimo/verificado/UMSA
        [HttpGet("acronimo/verificado/{acronimo}")]
        public async Task<ActionResult<Universidad>> GetUniversidadVerificadaPorAcronimo(string acronimo)
        {
            var universidad = await context.Universidad.FirstOrDefaultAsync(u => u.Acronimo.ToLower() == acronimo.ToLower() && u.EsVerificado && !u.IsDeleted);
            if (universidad == null)
            {
                return NotFound($"No se encontró la universidad verificada con el acrónimo '{acronimo}'.");
            }
            return Ok(universidad);
        }

        // GET: api/Universidad/acronimo/noVerificado/UMSA
        [HttpGet("acronimo/noVerificado/{acronimo}")]
        public async Task<ActionResult<Universidad>> GetUniversidadNoVerificadaPorAcronimo(string acronimo)
        {
            var universidad = await context.Universidad.FirstOrDefaultAsync(u => u.Acronimo.ToLower() == acronimo.ToLower() && !u.EsVerificado && !u.IsDeleted);
            if (universidad == null)
            {
                return NotFound($"No se encontró la universidad no verificada con el acrónimo '{acronimo}'.");
            }
            return Ok(universidad);
        }

        // GET: api/Universidad/dominioCorreo/unifranz.edu.bo
        [HttpGet("dominioCorreo/{dominioCorreo}")]
        public async Task<ActionResult<Universidad>> GetUniversidadPorDominio(string dominioCorreo)
        {
            var universidad = await context.Universidad.FirstOrDefaultAsync(u => u.DominioCorreo.ToLower() == dominioCorreo.ToLower() && !u.IsDeleted);
            if (universidad == null)
            {
                return NotFound($"No se encontró la universidad con el dominio '{dominioCorreo}' o ha sido borrada.");
            }
            return Ok(universidad);
        }

        // GET: api/Universidad/dominioCorreo/all/unifranz.edu.bo
        [HttpGet("dominioCorreo/all/{dominioCorreo}")]
        public async Task<ActionResult<Universidad>> GetUniversidadPorDominioAll(string dominioCorreo)
        {
            var universidad = await context.Universidad.FirstOrDefaultAsync(u => u.DominioCorreo.ToLower() == dominioCorreo.ToLower());
            if (universidad == null)
            {
                return NotFound($"No se encontró la universidad con el dominio '{dominioCorreo}'.");
            }
            return Ok(universidad);
        }

        // GET: api/Universidad/dominioCorreo/verificado/unifranz.edu.bo
        [HttpGet("dominioCorreo/verificado/{dominioCorreo}")]
        public async Task<ActionResult<Universidad>> GetUniversidadVerificadaPorDominio(string dominioCorreo)
        {
            var universidad = await context.Universidad.FirstOrDefaultAsync(u => u.DominioCorreo.ToLower() == dominioCorreo.ToLower() && u.EsVerificado && !u.IsDeleted);
            if (universidad == null)
            {
                return NotFound($"No se encontró la universidad verificada con el dominio '{dominioCorreo}'.");
            }
            return Ok(universidad);
        }

        // GET: api/Universidad/dominioCorreo/noVerificado/unifranz.edu.bo
        [HttpGet("dominioCorreo/noVerificado/{dominioCorreo}")]
        public async Task<ActionResult<Universidad>> GetUniversidadNoVerificadaPorDominio(string dominioCorreo)
        {
            var universidad = await context.Universidad.FirstOrDefaultAsync(u => u.DominioCorreo.ToLower() == dominioCorreo.ToLower() && !u.EsVerificado && !u.IsDeleted);
            if (universidad == null)
            {
                return NotFound($"No se encontró la universidad no verificada con el dominio '{dominioCorreo}'.");
            }
            return Ok(universidad);
        }
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetUniversidadCount()
        {
            var count = await context.Universidad.CountAsync(); // Asume que el DbSet se llama 'Universidades'
            return Ok(count);
        }
        // POST: api/Universidad
        [HttpPost]
        public async Task<ActionResult<Universidad>> PostUniversidad([FromBody] Universidad universidad)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var universidadExiste = await context.Universidad.AnyAsync(u =>
                u.Nombre.ToLower() == universidad.Nombre.ToLower() &&
                !u.IsDeleted);

            if (universidadExiste)
            {
                return BadRequest($"Ya existe una universidad activa llamada '{universidad.Nombre}'.");
            }

            universidad.Id = 0;
            universidad.EsVerificado = false;
            universidad.IsDeleted = false;

            context.Universidad.Add(universidad);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetUniversidad", new { id = universidad.Id }, universidad);
        }

        // PUT: api/Universidad/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUniversidad(int id, [FromBody] Universidad universidad)
        {
            if (id != universidad.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var universidadToUpdate = await context.Universidad.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
            if (universidadToUpdate == null)
            {
                return NotFound("Universidad no encontrada.");
            }

            var universidadDuplicada = await context.Universidad.AnyAsync(u =>
                u.Nombre.ToLower() == universidad.Nombre.ToLower() &&
                u.Id != id &&
                !u.IsDeleted);

            if (universidadDuplicada)
            {
                return BadRequest($"Ya existe otra universidad activa con el nombre '{universidad.Nombre}'.");
            }

            context.Entry(universidadToUpdate).CurrentValues.SetValues(universidad);
            context.Entry(universidadToUpdate).Property(u => u.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UniversidadExists(id))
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

        // PUT: api/Universidad/nombre/{nombre}
        [HttpPut("nombre/{nombre}")]
        public async Task<IActionResult> PutUniversidadPorNombre(string nombre, [FromBody] Universidad universidad)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var universidadToUpdate = await context.Universidad.FirstOrDefaultAsync(u => u.Nombre.ToLower() == nombre.ToLower() && !u.IsDeleted);
            if (universidadToUpdate == null)
            {
                return NotFound($"Universidad '{nombre}' no encontrada.");
            }

            var universidadDuplicada = await context.Universidad.AnyAsync(u =>
                u.Nombre.ToLower() == universidad.Nombre.ToLower() &&
                u.Id != universidadToUpdate.Id &&
                !u.IsDeleted);

            if (universidadDuplicada)
            {
                return BadRequest($"Ya existe otra universidad activa con el nombre '{universidad.Nombre}'.");
            }

            context.Entry(universidadToUpdate).CurrentValues.SetValues(universidad);
            context.Entry(universidadToUpdate).Property(u => u.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UniversidadExists(universidadToUpdate.Id))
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

        // DELETE: api/Universidad/5 (Borrado logico)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUniversidad(int id)
        {
            var universidad = await context.Universidad.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
            if (universidad == null)
            {
                return NotFound("Universidad no encontrada o ya ha sido borrada.");
            }

            universidad.IsDeleted = true;
            context.Entry(universidad).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool UniversidadExists(int id)
        {
            return context.Universidad.Any(e => e.Id == id);
        }
    }
}
