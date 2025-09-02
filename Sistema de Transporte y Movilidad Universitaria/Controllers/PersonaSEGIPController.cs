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
    public class PersonaSEGIPController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public PersonaSEGIPController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }

        // GET: api/PersonaSEGIP (Solo activos)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PersonaSEGIP>>> GetPersonasSEGIP()
        {
            return Ok(await context.PersonaSEGIP.Where(p => !p.IsDeleted).ToListAsync());
        }

        // GET: api/PersonaSEGIP/all (Todos, incluyendo borrados)
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<PersonaSEGIP>>> GetAllPersonasSEGIP()
        {
            return Ok(await context.PersonaSEGIP.ToListAsync());
        }

        // GET: api/PersonaSEGIP/id/c38c11e7-2b02-46a9-858e-01584c478a3c (Solo activos)
        [HttpGet("id/{id}")]
        public async Task<ActionResult<PersonaSEGIP>> GetPersonaSEGIPById(Guid id)
        {
            var persona = await context.PersonaSEGIP.FindAsync(id);

            if (persona == null || persona.IsDeleted)
            {
                return NotFound("Persona no encontrada o ha sido eliminada.");
            }

            return Ok(persona);
        }

        // GET: api/PersonaSEGIP/id/all/c38c11e7-2b02-46a9-858e-01584c478a3c (Todos, incluyendo borrados)
        [HttpGet("id/all/{id}")]
        public async Task<ActionResult<PersonaSEGIP>> GetPersonaSEGIPByIdAll(Guid id)
        {
            var persona = await context.PersonaSEGIP.FindAsync(id);

            if (persona == null)
            {
                return NotFound("Persona no encontrada.");
            }

            return Ok(persona);
        }

        // GET: api/PersonaSEGIP/numero/12345678 (Solo activos)
        [HttpGet("numero/{numeroIdentificacion}")]
        public async Task<ActionResult<PersonaSEGIP>> GetPersonaPorNumeroIdentificacion(string numeroIdentificacion)
        {
            var persona = await context.PersonaSEGIP
                                       .FirstOrDefaultAsync(p => p.NumeroIdentificacion.ToLower() == numeroIdentificacion.ToLower() && !p.IsDeleted);

            if (persona == null)
            {
                return NotFound($"No se encontro una persona con el numero de identificacion '{numeroIdentificacion}'.");
            }

            return Ok(persona);
        }

        // GET: api/PersonaSEGIP/numero/all/12345678 (Todos, incluyendo borrados)
        [HttpGet("numero/all/{numeroIdentificacion}")]
        public async Task<ActionResult<PersonaSEGIP>> GetPersonaPorNumeroIdentificacionAll(string numeroIdentificacion)
        {
            var persona = await context.PersonaSEGIP
                                       .FirstOrDefaultAsync(p => p.NumeroIdentificacion.ToLower() == numeroIdentificacion.ToLower());

            if (persona == null)
            {
                return NotFound($"No se encontro una persona con el numero de identificacion '{numeroIdentificacion}'.");
            }

            return Ok(persona);
        }


        // GET: api/PersonaSEGIP/nombre/Juan/Perez (Solo activos)
        [HttpGet("nombre/{nombreCompleto}/{apellido}")]
        public async Task<ActionResult<IEnumerable<PersonaSEGIP>>> GetPersonaPorNombreYApellido(string nombreCompleto, string apellido)
        {
            var personas = await context.PersonaSEGIP
                                         .Where(p => p.NombreCompleto.ToLower() == nombreCompleto.ToLower() && p.Apellido.ToLower() == apellido.ToLower() && !p.IsDeleted)
                                         .ToListAsync();

            if (!personas.Any())
            {
                return NotFound($"No se encontraron personas con el nombre '{nombreCompleto} {apellido}'.");
            }

            return Ok(personas);
        }

        // GET: api/PersonaSEGIP/nombre/all/Juan/Perez (Todos, incluyendo borrados)
        [HttpGet("nombre/all/{nombreCompleto}/{apellido}")]
        public async Task<ActionResult<IEnumerable<PersonaSEGIP>>> GetPersonaPorNombreYApellidoAll(string nombreCompleto, string apellido)
        {
            var personas = await context.PersonaSEGIP
                                         .Where(p => p.NombreCompleto.ToLower() == nombreCompleto.ToLower() && p.Apellido.ToLower() == apellido.ToLower())
                                         .ToListAsync();

            if (!personas.Any())
            {
                return NotFound($"No se encontraron personas con el nombre '{nombreCompleto} {apellido}'.");
            }

            return Ok(personas);
        }

        // GET: api/PersonaSEGIP/fecha/1990-01-01 (Solo activos)
        [HttpGet("fecha/{fechaNacimiento}")]
        public async Task<ActionResult<IEnumerable<PersonaSEGIP>>> GetPersonasPorFechaNacimiento(DateTime fechaNacimiento)
        {
            var personas = await context.PersonaSEGIP
                                         .Where(p => p.FechaNacimiento.HasValue && p.FechaNacimiento.Value.Date == fechaNacimiento.Date && !p.IsDeleted)
                                         .ToListAsync();

            if (!personas.Any())
            {
                return NotFound($"No se encontraron personas nacidas en la fecha '{fechaNacimiento.ToShortDateString()}'.");
            }

            return Ok(personas);
        }

        // GET: api/PersonaSEGIP/fecha/all/1990-01-01 (Todos, incluyendo borrados)
        [HttpGet("fecha/all/{fechaNacimiento}")]
        public async Task<ActionResult<IEnumerable<PersonaSEGIP>>> GetPersonasPorFechaNacimientoAll(DateTime fechaNacimiento)
        {
            var personas = await context.PersonaSEGIP
                                         .Where(p => p.FechaNacimiento.HasValue && p.FechaNacimiento.Value.Date == fechaNacimiento.Date)
                                         .ToListAsync();

            if (!personas.Any())
            {
                return NotFound($"No se encontraron personas nacidas en la fecha '{fechaNacimiento.ToShortDateString()}'.");
            }

            return Ok(personas);
        }

        // GET: api/PersonaSEGIP/lugar/1 (Solo activos)
        [HttpGet("lugar/{lugarNacimiento}")]
        public async Task<ActionResult<IEnumerable<PersonaSEGIP>>> GetPersonasPorLugarNacimiento(int lugarNacimiento)
        {
            var personas = await context.PersonaSEGIP
                                         .Where(p => p.LugarNacimiento.HasValue && p.LugarNacimiento.Value == lugarNacimiento && !p.IsDeleted)
                                         .ToListAsync();

            if (!personas.Any())
            {
                return NotFound($"No se encontraron personas nacidas en el lugar de nacimiento con ID '{lugarNacimiento}'.");
            }

            return Ok(personas);
        }

        // GET: api/PersonaSEGIP/lugar/all/1 (Todos, incluyendo borrados)
        [HttpGet("lugar/all/{lugarNacimiento}")]
        public async Task<ActionResult<IEnumerable<PersonaSEGIP>>> GetPersonasPorLugarNacimientoAll(int lugarNacimiento)
        {
            var personas = await context.PersonaSEGIP
                                         .Where(p => p.LugarNacimiento.HasValue && p.LugarNacimiento.Value == lugarNacimiento)
                                         .ToListAsync();

            if (!personas.Any())
            {
                return NotFound($"No se encontraron personas nacidas en el lugar de nacimiento con ID '{lugarNacimiento}'.");
            }

            return Ok(personas);
        }

        // POST: api/PersonaSEGIP
        [HttpPost]
        public async Task<ActionResult<PersonaSEGIP>> PostPersonaSEGIP([FromBody] PersonaSEGIPDto personaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tipoIdentificacionExiste = await context.TipoIdentificacion.AnyAsync(ti => ti.Id == personaDto.IdTipoIdentificacion && !ti.IsDeleted);
            if (!tipoIdentificacionExiste)
            {
                return BadRequest($"El tipo de identificacion con ID '{personaDto.IdTipoIdentificacion}' no existe o ha sido eliminado.");
            }

            if (personaDto.LugarNacimiento.HasValue)
            {
                var municipioExiste = await context.Municipio.AnyAsync(m => m.Id == personaDto.LugarNacimiento && !m.IsDeleted);
                if (!municipioExiste)
                {
                    return BadRequest($"El municipio con ID '{personaDto.LugarNacimiento}' no existe o ha sido eliminado.");
                }
            }

            var personaExiste = await context.PersonaSEGIP.AnyAsync(p =>
                p.IdTipoIdentificacion == personaDto.IdTipoIdentificacion &&
                p.NumeroIdentificacion.ToLower() == personaDto.NumeroIdentificacion.ToLower() &&
                !p.IsDeleted);

            if (personaExiste)
            {
                return Conflict($"Ya existe una persona con el tipo de identificacion '{personaDto.IdTipoIdentificacion}' y numero '{personaDto.NumeroIdentificacion}'.");
            }

            var persona = new PersonaSEGIP
            {
                Id = Guid.NewGuid(),
                IdTipoIdentificacion = personaDto.IdTipoIdentificacion,
                NumeroIdentificacion = personaDto.NumeroIdentificacion,
                NombreCompleto = personaDto.NombreCompleto,
                Apellido = personaDto.Apellido,
                FechaNacimiento = personaDto.FechaNacimiento,
                LugarNacimiento = personaDto.LugarNacimiento,
                Genero = personaDto.Genero,
                Direccion = personaDto.Direccion,
                IsDeleted = false // Siempre se crea como no eliminado.
            };

            context.PersonaSEGIP.Add(persona);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetPersonaSEGIPById", new { id = persona.Id }, persona);
        }

        // PUT: api/PersonaSEGIP/c38c11e7-2b02-46a9-858e-01584c478a3c
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPersonaSEGIPById(Guid id, [FromBody] PersonaSEGIPDto personaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var personaToUpdate = await context.PersonaSEGIP.FindAsync(id);
            if (personaToUpdate == null || personaToUpdate.IsDeleted)
            {
                return NotFound("No se encontro la persona.");
            }

            var tipoIdentificacionExiste = await context.TipoIdentificacion.AnyAsync(ti => ti.Id == personaDto.IdTipoIdentificacion && !ti.IsDeleted);
            if (!tipoIdentificacionExiste)
            {
                return BadRequest($"El tipo de identificacion con ID '{personaDto.IdTipoIdentificacion}' no existe o ha sido eliminado.");
            }

            if (personaDto.LugarNacimiento.HasValue)
            {
                var municipioExiste = await context.Municipio.AnyAsync(m => m.Id == personaDto.LugarNacimiento && !m.IsDeleted);
                if (!municipioExiste)
                {
                    return BadRequest($"El municipio con ID '{personaDto.LugarNacimiento}' no existe o ha sido eliminado.");
                }
            }

            var personaDuplicada = await context.PersonaSEGIP.AnyAsync(p =>
                p.IdTipoIdentificacion == personaDto.IdTipoIdentificacion &&
                p.NumeroIdentificacion.ToLower() == personaDto.NumeroIdentificacion.ToLower() &&
                p.Id != id &&
                !p.IsDeleted);

            if (personaDuplicada)
            {
                return Conflict($"Ya existe otra persona con el tipo de identificacion '{personaDto.IdTipoIdentificacion}' y numero '{personaDto.NumeroIdentificacion}'.");
            }

            // Actualiza los campos desde el DTO
            personaToUpdate.IdTipoIdentificacion = personaDto.IdTipoIdentificacion;
            personaToUpdate.NumeroIdentificacion = personaDto.NumeroIdentificacion;
            personaToUpdate.NombreCompleto = personaDto.NombreCompleto;
            personaToUpdate.Apellido = personaDto.Apellido;
            personaToUpdate.FechaNacimiento = personaDto.FechaNacimiento;
            personaToUpdate.LugarNacimiento = personaDto.LugarNacimiento;
            personaToUpdate.Genero = personaDto.Genero;
            personaToUpdate.Direccion = personaDto.Direccion;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PersonaExists(id))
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

        // PUT: api/PersonaSEGIP/restore/c38c11e7-2b02-46a9-858e-01584c478a3c
        [HttpPut("restore/{id}")]
        public async Task<IActionResult> RestorePersonaSEGIP(Guid id)
        {
            var persona = await context.PersonaSEGIP.FindAsync(id);
            if (persona == null)
            {
                return NotFound("Persona no encontrada.");
            }
            if (!persona.IsDeleted)
            {
                return BadRequest("La persona no está eliminada, no se puede restaurar.");
            }

            persona.IsDeleted = false;
            context.Entry(persona).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/PersonaSEGIP/c38c11e7-2b02-46a9-858e-01584c478a3c (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePersonaSEGIP(Guid id)
        {
            var persona = await context.PersonaSEGIP.FindAsync(id);
            if (persona == null || persona.IsDeleted)
            {
                return NotFound("No se encontro la persona o ya ha sido eliminada.");
            }

            persona.IsDeleted = true;
            context.Entry(persona).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("PorIdentificacion")]
        public async Task<IActionResult> DeletePersonaSEGIPByTipoYNumero([FromBody] PersonaIdentificacionDto identificacionDto)
        {
            var persona = await context.PersonaSEGIP
                .FirstOrDefaultAsync(p => p.NumeroIdentificacion.ToLower() == identificacionDto.NumeroIdentificacion.ToLower() &&
                                           p.IdTipoIdentificacion == identificacionDto.IdTipoIdentificacion);

            if (persona == null)
            {
                return NotFound("No se encontro la persona con la identificacion proporcionada.");
            }

            if (persona.IsDeleted)
            {
                return BadRequest("La persona ya ha sido eliminada lógicamente.");
            }

            persona.IsDeleted = true;
            context.Entry(persona).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return NoContent();
        }

        private bool PersonaExists(Guid id)
        {
            return context.PersonaSEGIP.Any(e => e.Id == id && !e.IsDeleted);
        }

        public class PersonaSEGIPDto
        {
            [Required(ErrorMessage = "Debe especificarse un tipo de identificación.")]
            public int IdTipoIdentificacion { get; set; }

            [Required(ErrorMessage = "El número de identificación es obligatorio.")]
            [StringLength(50, MinimumLength = 3, ErrorMessage = "El número de identificación debe tener entre 3 y 50 caracteres.")]
            public string NumeroIdentificacion { get; set; }

            [Required(ErrorMessage = "El nombre completo es obligatorio.")]
            [StringLength(200, MinimumLength = 5, ErrorMessage = "El nombre completo debe tener entre 5 y 200 caracteres.")]
            [RegularExpression(@"^[a-zA-ZÁÉÍÓÚáéíóúñÑ\s'-]+$", ErrorMessage = "El nombre completo solo puede contener letras y espacios.")]
            public string NombreCompleto { get; set; }

            [Required(ErrorMessage = "El apellido completo es obligatorio.")]
            [StringLength(200, MinimumLength = 5, ErrorMessage = "El apellido completo debe tener entre 5 y 200 caracteres.")]
            [RegularExpression(@"^[a-zA-ZÁÉÍÓÚáéíóúñÑ\s'-]+$", ErrorMessage = "El apellido completo solo puede contener letras y espacios.")]
            public string Apellido { get; set; }

            [DataType(DataType.Date)]
            public DateTime? FechaNacimiento { get; set; }

            public int? LugarNacimiento { get; set; }

            [Required(ErrorMessage = "El género es obligatorio.")]
            [RegularExpression(@"^(Masculino|Femenino|Otro)$", ErrorMessage = "El género debe ser 'Masculino', 'Femenino' u 'Otro'.")]
            public string Genero { get; set; }

            [Required(ErrorMessage = "La dirección es obligatoria.")]
            [StringLength(300, MinimumLength = 5, ErrorMessage = "La dirección debe tener entre 5 y 300 caracteres.")]
            [RegularExpression(@"^[a-zA-Z0-9ÁÉÍÓÚáéíóúñÑ#\.\,\-°º\s]+$", ErrorMessage = "La dirección contiene caracteres inválidos.")]
            public string Direccion { get; set; }
        }

        public class PersonaIdentificacionDto
        {
            [Required(ErrorMessage = "El tipo de identificación es obligatorio.")]
            public int IdTipoIdentificacion { get; set; }

            [Required(ErrorMessage = "El número de identificación es obligatorio.")]
            public string NumeroIdentificacion { get; set; }
        }
    }
}
