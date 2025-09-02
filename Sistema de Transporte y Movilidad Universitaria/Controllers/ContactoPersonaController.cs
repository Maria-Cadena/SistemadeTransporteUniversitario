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
    public class ContactoPersonaController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public ContactoPersonaController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/ContactoPersona (Solo activos)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosPersona()
        {
            return Ok(await context.ContactoPersona.Where(cp => !cp.IsDeleted).ToListAsync());
        }

        // GET: api/ContactoPersona/all (Todos, incluyendo borrados)
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetAllContactosPersona()
        {
            return Ok(await context.ContactoPersona.ToListAsync());
        }

        // GET: api/ContactoPersona/verificado (Solo contactos verificados y no borrados)
        [HttpGet("verificado")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosVerificados()
        {
            return Ok(await context.ContactoPersona.Where(cp => cp.EsVerificado && !cp.IsDeleted).ToListAsync());
        }

        // GET: api/ContactoPersona/noVerificado (Solo contactos no verificados y no borrados)
        [HttpGet("noVerificado")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosNoVerificados()
        {
            return Ok(await context.ContactoPersona.Where(cp => !cp.EsVerificado && !cp.IsDeleted).ToListAsync());
        }

        // GET: api/ContactoPersona/5 (Solo activos)
        [HttpGet("{id}")]
        public async Task<ActionResult<ContactoPersona>> GetContactoPersona(Guid id)
        {
            var contactoPersona = await context.ContactoPersona.FirstOrDefaultAsync(cp => cp.Id == id && !cp.IsDeleted);

            if (contactoPersona == null)
            {
                return NotFound("No se encontro el contacto de persona.");
            }

            return Ok(contactoPersona);
        }

        // GET: api/ContactoPersona/all/5 (Todos, incluyendo borrados)
        [HttpGet("all/{id}")]
        public async Task<ActionResult<ContactoPersona>> GetContactoPersonaAll(Guid id)
        {
            var contactoPersona = await context.ContactoPersona.FindAsync(id);

            if (contactoPersona == null)
            {
                return NotFound("No se encontro el contacto de persona.");
            }

            return Ok(contactoPersona);
        }

        // GET: api/ContactoPersona/persona/c38c11e7-2b02-46a9-858e-01584c478a3c (Solo activos)
        [HttpGet("persona/{idPersona}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosPorPersona(Guid idPersona)
        {
            var contactos = await context.ContactoPersona
                                         .Where(cp => cp.IdPersona == idPersona && !cp.IsDeleted)
                                         .ToListAsync();

            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos para la persona con ID '{idPersona}'.");
            }

            return Ok(contactos);
        }

        // GET: api/ContactoPersona/persona/all/c38c11e7-2b02-46a9-858e-01584c478a3c (Todos, incluyendo borrados)
        [HttpGet("persona/all/{idPersona}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosPorPersonaAll(Guid idPersona)
        {
            var contactos = await context.ContactoPersona
                                         .Where(cp => cp.IdPersona == idPersona)
                                         .ToListAsync();

            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos para la persona con ID '{idPersona}'.");
            }

            return Ok(contactos);
        }

        // GET: api/ContactoPersona/persona/verificado/c38c11e7-2b02-46a9-858e-01584c478a3c
        [HttpGet("persona/verificado/{idPersona}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosVerificadosPorPersona(Guid idPersona)
        {
            var contactos = await context.ContactoPersona
                                         .Where(cp => cp.IdPersona == idPersona && cp.EsVerificado && !cp.IsDeleted)
                                         .ToListAsync();

            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos verificados para la persona con ID '{idPersona}'.");
            }
            return Ok(contactos);
        }

        // GET: api/ContactoPersona/persona/noVerificado/c38c11e7-2b02-46a9-858e-01584c478a3c
        [HttpGet("persona/noVerificado/{idPersona}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosNoVerificadosPorPersona(Guid idPersona)
        {
            var contactos = await context.ContactoPersona
                                         .Where(cp => cp.IdPersona == idPersona && !cp.EsVerificado && !cp.IsDeleted)
                                         .ToListAsync();

            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos no verificados para la persona con ID '{idPersona}'.");
            }
            return Ok(contactos);
        }

        // GET: api/ContactoPersona/persona/c38c11e7-2b02-46a9-858e-01584c478a3c/tipo/1 (Solo activos)
        [HttpGet("persona/{idPersona}/tipo/{idTipoContacto}")]
        public async Task<ActionResult<ContactoPersona>> GetContactoPorPersonaYTipo(Guid idPersona, int idTipoContacto)
        {
            var contacto = await context.ContactoPersona
                                        .FirstOrDefaultAsync(cp => cp.IdPersona == idPersona && cp.IdTipoContacto == idTipoContacto && !cp.IsDeleted);

            if (contacto == null)
            {
                return NotFound($"No se encontro un contacto de tipo '{idTipoContacto}' para la persona '{idPersona}'.");
            }

            return Ok(contacto);
        }

        // GET: api/ContactoPersona/persona/all/c38c11e7-2b02-46a9-858e-01584c478a3c/tipo/all/1 (Todos, incluyendo borrados)
        [HttpGet("persona/all/{idPersona}/tipo/all/{idTipoContacto}")]
        public async Task<ActionResult<ContactoPersona>> GetContactoPorPersonaYTipoAll(Guid idPersona, int idTipoContacto)
        {
            var contacto = await context.ContactoPersona
                                        .FirstOrDefaultAsync(cp => cp.IdPersona == idPersona && cp.IdTipoContacto == idTipoContacto);

            if (contacto == null)
            {
                return NotFound($"No se encontro un contacto de tipo '{idTipoContacto}' para la persona '{idPersona}'.");
            }

            return Ok(contacto);
        }

        // GET: api/ContactoPersona/persona/c38c11e7-2b02-46a9-858e-01584c478a3c/tipo/verificado/1
        [HttpGet("persona/{idPersona}/tipo/verificado/{idTipoContacto}")]
        public async Task<ActionResult<ContactoPersona>> GetContactoVerificadoPorPersonaYTipo(Guid idPersona, int idTipoContacto)
        {
            var contacto = await context.ContactoPersona
                                        .FirstOrDefaultAsync(cp => cp.IdPersona == idPersona && cp.IdTipoContacto == idTipoContacto && cp.EsVerificado && !cp.IsDeleted);

            if (contacto == null)
            {
                return NotFound($"No se encontro un contacto verificado de tipo '{idTipoContacto}' para la persona '{idPersona}'.");
            }

            return Ok(contacto);
        }

        // GET: api/ContactoPersona/persona/c38c11e7-2b02-46a9-858e-01584c478a3c/tipo/noVerificado/1
        [HttpGet("persona/{idPersona}/tipo/noVerificado/{idTipoContacto}")]
        public async Task<ActionResult<ContactoPersona>> GetContactoNoVerificadoPorPersonaYTipo(Guid idPersona, int idTipoContacto)
        {
            var contacto = await context.ContactoPersona
                                        .FirstOrDefaultAsync(cp => cp.IdPersona == idPersona && cp.IdTipoContacto == idTipoContacto && !cp.EsVerificado && !cp.IsDeleted);

            if (contacto == null)
            {
                return NotFound($"No se encontro un contacto no verificado de tipo '{idTipoContacto}' para la persona '{idPersona}'.");
            }

            return Ok(contacto);
        }

        // GET: api/ContactoPersona/tipo/1
        [HttpGet("tipo/{idTipoContacto}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosPorTipo(int idTipoContacto)
        {
            var contactos = await context.ContactoPersona.Where(cp => cp.IdTipoContacto == idTipoContacto && !cp.IsDeleted).ToListAsync();
            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos para el tipo de contacto '{idTipoContacto}'.");
            }
            return Ok(contactos);
        }

        // GET: api/ContactoPersona/tipo/all/1
        [HttpGet("tipo/all/{idTipoContacto}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetAllContactosPorTipo(int idTipoContacto)
        {
            var contactos = await context.ContactoPersona.Where(cp => cp.IdTipoContacto == idTipoContacto).ToListAsync();
            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos para el tipo de contacto '{idTipoContacto}'.");
            }
            return Ok(contactos);
        }

        // GET: api/ContactoPersona/tipo/verificado/1
        [HttpGet("tipo/verificado/{idTipoContacto}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosVerificadosPorTipo(int idTipoContacto)
        {
            var contactos = await context.ContactoPersona.Where(cp => cp.IdTipoContacto == idTipoContacto && cp.EsVerificado && !cp.IsDeleted).ToListAsync();
            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos verificados para el tipo de contacto '{idTipoContacto}'.");
            }
            return Ok(contactos);
        }

        // GET: api/ContactoPersona/tipo/noVerificado/1
        [HttpGet("tipo/noVerificado/{idTipoContacto}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosNoVerificadosPorTipo(int idTipoContacto)
        {
            var contactos = await context.ContactoPersona.Where(cp => cp.IdTipoContacto == idTipoContacto && !cp.EsVerificado && !cp.IsDeleted).ToListAsync();
            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos no verificados para el tipo de contacto '{idTipoContacto}'.");
            }
            return Ok(contactos);
        }

        // GET: api/ContactoPersona/numeroIdentificacion/12345678
        [HttpGet("numeroIdentificacion/{numeroIdentificacion}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosPorNumeroIdentificacion(string numeroIdentificacion)
        {
            var persona = await context.PersonaSEGIP.FirstOrDefaultAsync(p => p.NumeroIdentificacion.ToLower() == numeroIdentificacion.ToLower());
            if (persona == null || persona.IsDeleted)
            {
                return NotFound($"No se encontró la persona con número de identificación '{numeroIdentificacion}' o ha sido eliminada.");
            }
            var contactos = await context.ContactoPersona.Where(cp => cp.IdPersona == persona.Id && !cp.IsDeleted).ToListAsync();
            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos para la persona con número de identificación '{numeroIdentificacion}'.");
            }
            return Ok(contactos);
        }

        // GET: api/ContactoPersona/numeroIdentificacion/all/12345678
        [HttpGet("numeroIdentificacion/all/{numeroIdentificacion}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetAllContactosPorNumeroIdentificacion(string numeroIdentificacion)
        {
            var persona = await context.PersonaSEGIP.FirstOrDefaultAsync(p => p.NumeroIdentificacion.ToLower() == numeroIdentificacion.ToLower());
            if (persona == null)
            {
                return NotFound($"No se encontró la persona con número de identificación '{numeroIdentificacion}'.");
            }
            var contactos = await context.ContactoPersona.Where(cp => cp.IdPersona == persona.Id).ToListAsync();
            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos para la persona con número de identificación '{numeroIdentificacion}'.");
            }
            return Ok(contactos);
        }

        // GET: api/ContactoPersona/numeroIdentificacion/verificado/12345678
        [HttpGet("numeroIdentificacion/verificado/{numeroIdentificacion}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosVerificadosPorNumeroIdentificacion(string numeroIdentificacion)
        {
            var persona = await context.PersonaSEGIP.FirstOrDefaultAsync(p => p.NumeroIdentificacion.ToLower() == numeroIdentificacion.ToLower());
            if (persona == null || persona.IsDeleted)
            {
                return NotFound($"No se encontró la persona con número de identificación '{numeroIdentificacion}' o ha sido eliminada.");
            }
            var contactos = await context.ContactoPersona.Where(cp => cp.IdPersona == persona.Id && cp.EsVerificado && !cp.IsDeleted).ToListAsync();
            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos verificados para la persona con número de identificación '{numeroIdentificacion}'.");
            }
            return Ok(contactos);
        }

        // GET: api/ContactoPersona/numeroIdentificacion/noVerificado/12345678
        [HttpGet("numeroIdentificacion/noVerificado/{numeroIdentificacion}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosNoVerificadosPorNumeroIdentificacion(string numeroIdentificacion)
        {
            var persona = await context.PersonaSEGIP.FirstOrDefaultAsync(p => p.NumeroIdentificacion.ToLower() == numeroIdentificacion.ToLower());
            if (persona == null || persona.IsDeleted)
            {
                return NotFound($"No se encontró la persona con número de identificación '{numeroIdentificacion}' o ha sido eliminada.");
            }
            var contactos = await context.ContactoPersona.Where(cp => cp.IdPersona == persona.Id && !cp.EsVerificado && !cp.IsDeleted).ToListAsync();
            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos no verificados para la persona con número de identificación '{numeroIdentificacion}'.");
            }
            return Ok(contactos);
        }

        // GET: api/ContactoPersona/nombre/Juan/Perez
        [HttpGet("nombre/{nombreCompleto}/{apellido}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosPorNombre(string nombreCompleto, string apellido)
        {
            var persona = await context.PersonaSEGIP.FirstOrDefaultAsync(p => p.NombreCompleto.ToLower() == nombreCompleto.ToLower() && p.Apellido.ToLower() == apellido.ToLower() && !p.IsDeleted);
            if (persona == null)
            {
                return NotFound($"No se encontró la persona con el nombre '{nombreCompleto} {apellido}'.");
            }
            var contactos = await context.ContactoPersona.Where(cp => cp.IdPersona == persona.Id && !cp.IsDeleted).ToListAsync();
            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos para la persona con nombre '{nombreCompleto} {apellido}'.");
            }
            return Ok(contactos);
        }

        // GET: api/ContactoPersona/nombre/all/Juan/Perez
        [HttpGet("nombre/all/{nombreCompleto}/{apellido}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetAllContactosPorNombre(string nombreCompleto, string apellido)
        {
            var persona = await context.PersonaSEGIP.FirstOrDefaultAsync(p => p.NombreCompleto.ToLower() == nombreCompleto.ToLower() && p.Apellido.ToLower() == apellido.ToLower());
            if (persona == null)
            {
                return NotFound($"No se encontró la persona con el nombre '{nombreCompleto} {apellido}'.");
            }
            var contactos = await context.ContactoPersona.Where(cp => cp.IdPersona == persona.Id).ToListAsync();
            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos para la persona con nombre '{nombreCompleto} {apellido}'.");
            }
            return Ok(contactos);
        }

        // GET: api/ContactoPersona/nombre/verificado/Juan/Perez
        [HttpGet("nombre/verificado/{nombreCompleto}/{apellido}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosVerificadosPorNombre(string nombreCompleto, string apellido)
        {
            var persona = await context.PersonaSEGIP.FirstOrDefaultAsync(p => p.NombreCompleto.ToLower() == nombreCompleto.ToLower() && p.Apellido.ToLower() == apellido.ToLower() && !p.IsDeleted);
            if (persona == null)
            {
                return NotFound($"No se encontró la persona con el nombre '{nombreCompleto} {apellido}'.");
            }
            var contactos = await context.ContactoPersona.Where(cp => cp.IdPersona == persona.Id && cp.EsVerificado && !cp.IsDeleted).ToListAsync();
            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos verificados para la persona con nombre '{nombreCompleto} {apellido}'.");
            }
            return Ok(contactos);
        }

        // GET: api/ContactoPersona/nombre/noVerificado/Juan/Perez
        [HttpGet("nombre/noVerificado/{nombreCompleto}/{apellido}")]
        public async Task<ActionResult<IEnumerable<ContactoPersona>>> GetContactosNoVerificadosPorNombre(string nombreCompleto, string apellido)
        {
            var persona = await context.PersonaSEGIP.FirstOrDefaultAsync(p => p.NombreCompleto.ToLower() == nombreCompleto.ToLower() && p.Apellido.ToLower() == apellido.ToLower() && !p.IsDeleted);
            if (persona == null)
            {
                return NotFound($"No se encontró la persona con el nombre '{nombreCompleto} {apellido}'.");
            }
            var contactos = await context.ContactoPersona.Where(cp => cp.IdPersona == persona.Id && !cp.EsVerificado && !cp.IsDeleted).ToListAsync();
            if (!contactos.Any())
            {
                return NotFound($"No se encontraron contactos no verificados para la persona con nombre '{nombreCompleto} {apellido}'.");
            }
            return Ok(contactos);
        }

        // POST: api/ContactoPersona
        [HttpPost]
        public async Task<ActionResult<ContactoPersona>> PostContactoPersona([FromBody] ContactoPersonaCreacionDto contactoPersonaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var persona = await context.PersonaSEGIP.FirstOrDefaultAsync(p => p.NumeroIdentificacion.ToLower() == contactoPersonaDto.NumeroIdentificacion.ToLower() && !p.IsDeleted);
            if (persona == null)
            {
                return BadRequest($"La persona con numero de identificacion '{contactoPersonaDto.NumeroIdentificacion}' no existe o ha sido eliminada.");
            }

            var tipoContactoExiste = await context.TipoContacto.AnyAsync(tc => tc.Id == contactoPersonaDto.IdTipoContacto && !tc.IsDeleted);
            if (!tipoContactoExiste)
            {
                return BadRequest($"El tipo de contacto con ID '{contactoPersonaDto.IdTipoContacto}' no existe o ha sido eliminado.");
            }

            var contactoExiste = await context.ContactoPersona.AnyAsync(cp =>
                cp.IdPersona == persona.Id &&
                cp.IdTipoContacto == contactoPersonaDto.IdTipoContacto &&
                cp.Valor.ToLower() == contactoPersonaDto.Valor.ToLower() &&
                !cp.IsDeleted);

            if (contactoExiste)
            {
                return Conflict("Esta combinacion de persona, tipo y valor de contacto ya existe.");
            }
            var contactoPersona = new ContactoPersona
            {
                Id = Guid.NewGuid(),
                IdPersona = persona.Id,
                IdTipoContacto = contactoPersonaDto.IdTipoContacto,
                Valor = contactoPersonaDto.Valor,
                EsVerificado = false,
                IsDeleted = false
            };

            context.ContactoPersona.Add(contactoPersona);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetContactoPersona", new { id = contactoPersona.Id }, contactoPersona);
        }

        // PUT: api/ContactoPersona/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutContactoPersona(Guid id, [FromBody] ContactoPersona contactoPersona)
        {
            if (id != contactoPersona.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var contactoToUpdate = await context.ContactoPersona.FirstOrDefaultAsync(cp => cp.Id == id && !cp.IsDeleted);
            if (contactoToUpdate == null)
            {
                return NotFound("No se encontro el contacto de persona.");
            }

            var personaExiste = await context.PersonaSEGIP.AnyAsync(p => p.Id == contactoPersona.IdPersona && !p.IsDeleted);
            if (!personaExiste)
            {
                return BadRequest($"La persona con ID '{contactoPersona.IdPersona}' no existe o ha sido eliminada.");
            }
            var tipoContactoExiste = await context.TipoContacto.AnyAsync(tc => tc.Id == contactoPersona.IdTipoContacto && !tc.IsDeleted);
            if (!tipoContactoExiste)
            {
                return BadRequest($"El tipo de contacto con ID '{contactoPersona.IdTipoContacto}' no existe o ha sido eliminado.");
            }

            var contactoDuplicado = await context.ContactoPersona.AnyAsync(cp =>
                cp.IdPersona == contactoPersona.IdPersona &&
                cp.IdTipoContacto == contactoPersona.IdTipoContacto &&
                cp.Valor.ToLower() == contactoPersona.Valor.ToLower() &&
                cp.Id != id &&
                !cp.IsDeleted);

            if (contactoDuplicado)
            {
                return Conflict("Esta combinacion de persona, tipo y valor de contacto ya existe.");
            }

            contactoToUpdate.Valor = contactoPersona.Valor;
            contactoToUpdate.EsVerificado = contactoPersona.EsVerificado;
            context.Entry(contactoToUpdate).State = EntityState.Modified;
            context.Entry(contactoToUpdate).Property(cp => cp.IsDeleted).IsModified = false;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.ContactoPersona.AnyAsync(cp => cp.Id == id))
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

        // PUT: api/ContactoPersona/numeroIdentificacion/{numeroIdentificacion}/tipo/{idTipoContacto}
        [HttpPut("numeroIdentificacion/{numeroIdentificacion}/tipo/{idTipoContacto}")]
        public async Task<IActionResult> PutContactoPersonaPorNumeroEIdentificacion(string numeroIdentificacion, int idTipoContacto, [FromBody] ContactoPersonaDto contactoPersonaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var persona = await context.PersonaSEGIP.FirstOrDefaultAsync(p => p.NumeroIdentificacion.ToLower() == numeroIdentificacion.ToLower() && !p.IsDeleted);
            if (persona == null)
            {
                return NotFound($"No se encontró la persona con el número de identificación '{numeroIdentificacion}'.");
            }

            var contactoToUpdate = await context.ContactoPersona.FirstOrDefaultAsync(cp =>
                cp.IdPersona == persona.Id &&
                cp.IdTipoContacto == idTipoContacto &&
                !cp.IsDeleted);

            if (contactoToUpdate == null)
            {
                return NotFound($"No se encontró el contacto de tipo '{idTipoContacto}' para la persona con número de identificación '{numeroIdentificacion}'.");
            }

            contactoToUpdate.Valor = contactoPersonaDto.Valor;
            contactoToUpdate.EsVerificado = contactoPersonaDto.EsVerificado;
            context.Entry(contactoToUpdate).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/ContactoPersona/5 (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContactoPersona(Guid id)
        {
            var contactoPersona = await context.ContactoPersona.FirstOrDefaultAsync(cp => cp.Id == id && !cp.IsDeleted);
            if (contactoPersona == null)
            {
                return NotFound("No se encontro el contacto de persona.");
            }

            contactoPersona.IsDeleted = true;
            context.Entry(contactoPersona).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/ContactoPersona/numeroIdentificacion/{numeroIdentificacion}/tipo/{idTipoContacto}
        [HttpDelete("numeroIdentificacion/{numeroIdentificacion}/tipo/{idTipoContacto}")]
        public async Task<IActionResult> DeleteContactoPersonaPorNumeroIdentificacionYTipo(string numeroIdentificacion, int idTipoContacto)
        {
            var persona = await context.PersonaSEGIP.FirstOrDefaultAsync(p => p.NumeroIdentificacion.ToLower() == numeroIdentificacion.ToLower() && !p.IsDeleted);
            if (persona == null)
            {
                return NotFound($"No se encontró la persona con el número de identificación '{numeroIdentificacion}'.");
            }

            var contacto = await context.ContactoPersona.FirstOrDefaultAsync(cp =>
                cp.IdPersona == persona.Id &&
                cp.IdTipoContacto == idTipoContacto &&
                !cp.IsDeleted);

            if (contacto == null)
            {
                return NotFound($"No se encontró el contacto de tipo '{idTipoContacto}' para la persona con número de identificación '{numeroIdentificacion}'.");
            }

            contacto.IsDeleted = true;
            context.Entry(contacto).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        public class ContactoPersonaCreacionDto
        {
            [Required]
            public string NumeroIdentificacion { get; set; }

            [Required]
            public int IdTipoContacto { get; set; }

            [Required, StringLength(255)]
            public string Valor { get; set; }
        }

        public class ContactoPersonaDto
        {
            [Required]
            public string Valor { get; set; }
            public bool EsVerificado { get; set; }
        }
    }
}
