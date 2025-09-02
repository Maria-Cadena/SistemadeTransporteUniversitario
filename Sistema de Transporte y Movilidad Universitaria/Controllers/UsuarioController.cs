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
    public class UsuarioController : ControllerBase
    {
        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;

        public UsuarioController(Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context)
        {
            this.context = context;
        }
        // GET: api/Usuario
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            // Retorna solo los usuarios activos por defecto.
            return Ok(await context.Usuario
                .Where(u => u.EsActivo)
                .Include(u => u.Persona)
                .Include(u => u.Perfil)
                .Include(u => u.UsuarioTipos)
                .Include(u => u.UsuarioRoles)
                .ToListAsync());
        }

        // GET: api/Usuario/todos (Endpoint administrativo para ver todos los usuarios, activos e inactivos)
        [HttpGet("todos")]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetTodosUsuarios()
        {
            return Ok(await context.Usuario
                .Include(u => u.Persona)
                .Include(u => u.Perfil)
                .Include(u => u.UsuarioTipos)
                .Include(u => u.UsuarioRoles)
                .ToListAsync());
        }

        // GET: api/Usuario/5a7f9a1f-4b8c-4c9f-8d2b-6f8e7c1a9b0c
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(Guid id)
        {
            var usuario = await context.Usuario
                .Include(u => u.Persona)
                .Include(u => u.Perfil)
                .Include(u => u.UsuarioTipos)
                .Include(u => u.UsuarioRoles)
                .FirstOrDefaultAsync(u => u.Id == id && u.EsActivo);

            if (usuario == null)
            {
                return NotFound("Usuario no encontrado o no esta activo.");
            }

            return Ok(usuario);
        }

        // GET: api/Usuario/email/usuario@ejemplo.com
        [HttpGet("email/{email}")]
        public async Task<ActionResult<Usuario>> GetUsuarioPorEmail(string email)
        {
            var usuario = await context.Usuario
                .Include(u => u.Persona)
                .Include(u => u.Perfil)
                .Include(u => u.UsuarioTipos)
                .Include(u => u.UsuarioRoles)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower() && u.EsActivo);

            if (usuario == null)
            {
                return NotFound($"No se encontro un usuario activo con el correo '{email}'.");
            }

            return Ok(usuario);
        }

        [HttpGet("count")]
        public async Task<ActionResult<int>> GetTotalUsuarios()
        {
            // Cuenta solo los usuarios activos
            return await context.Usuario.CountAsync(u => u.EsActivo);
        }

        // POST: api/Usuario
        // Ahora acepta un DTO para crear el usuario, buscando a la persona por su número y tipo de identificación.
        [HttpPost]
        public async Task<ActionResult<Usuario>> PostUsuario([FromBody] UsuarioCreationDto usuarioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 1. Buscar la persona por su numero y tipo de identificacion
            var persona = await context.PersonaSEGIP
                .FirstOrDefaultAsync(p =>
                    p.NumeroIdentificacion == usuarioDto.NumeroIdentificacion &&
                    p.IdTipoIdentificacion == usuarioDto.IdTipoIdentificacion &&
                    !p.IsDeleted);

            if (persona == null)
            {
                return NotFound($"No se encontró una persona activa con el número de identificación '{usuarioDto.NumeroIdentificacion}' y el tipo de identificación proporcionado.");
            }

            // 2. Validar que el email no esté ya en uso por otro usuario (y por otra persona)
            var emailExiste = await context.Usuario.AnyAsync(u =>
                u.Email.ToLower() == usuarioDto.Email.ToLower() && u.EsActivo);

            if (emailExiste)
            {
                return Conflict("Ya existe un usuario activo con el mismo correo electronico.");
            }

            // 3. Crear el nuevo objeto Usuario y enlazarlo con la persona encontrada.
            var nuevoUsuario = new Usuario
            {
                Id = Guid.NewGuid(),
                IdPersona = persona.Id,
                Email = usuarioDto.Email,
                FechaRegistro = DateTime.Now,
                EsActivo = true
            };

            context.Usuario.Add(nuevoUsuario);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetUsuario", new { id = nuevoUsuario.Id }, nuevoUsuario);
        }

        // PUT: api/Usuario/5a7f9a1f-4b8c-4c9f-8d2b-6f8e7c1a9b0c
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuario(Guid id, [FromBody] Usuario usuario)
        {
            if (id != usuario.Id)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo de la solicitud.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioToUpdate = await context.Usuario.FirstOrDefaultAsync(u => u.Id == id && u.EsActivo);
            if (usuarioToUpdate == null)
            {
                return NotFound("Usuario no encontrado o no esta activo.");
            }

            // Validar la persona si se ha cambiado.
            if (usuario.IdPersona.HasValue && usuarioToUpdate.IdPersona != usuario.IdPersona)
            {
                var personaExiste = await context.PersonaSEGIP.AnyAsync(p => p.Id == usuario.IdPersona.Value && !p.IsDeleted);
                if (!personaExiste)
                {
                    return BadRequest($"La persona con ID '{usuario.IdPersona.Value}' no existe o ha sido eliminada.");
                }
            }

            // Validar la unicidad del email para la actualizacion, excluyendo al usuario actual.
            var emailDuplicado = await context.Usuario.AnyAsync(u =>
                u.Email.ToLower() == usuario.Email.ToLower() && u.Id != id && u.EsActivo);

            if (emailDuplicado)
            {
                return Conflict("Ya existe otro usuario activo con el mismo correo electronico.");
            }

            // Actualizar solo las propiedades permitidas (ej. Email, IdPersona, EsActivo)
            usuarioToUpdate.Email = usuario.Email;
            usuarioToUpdate.IdPersona = usuario.IdPersona;
            usuarioToUpdate.EsActivo = usuario.EsActivo;
            context.Entry(usuarioToUpdate).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Usuario.AnyAsync(u => u.Id == id))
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

        // PUT: api/Usuario/5a7f9a1f-4b8c-4c9f-8d2b-6f8e7c1a9b0c/estado/false
        [HttpPut("{id}/estado/{esActivo}")]
        public async Task<IActionResult> CambiarEstadoUsuario(Guid id, bool esActivo)
        {
            var usuario = await context.Usuario.FindAsync(id);
            if (usuario == null)
            {
                return NotFound("Usuario no encontrado.");
            }

            // Realiza el borrado lógico en lugar de físico
            usuario.EsActivo = esActivo;
            context.Entry(usuario).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return Ok($"El estado del usuario ha sido cambiado a {(esActivo ? "Activo" : "Inactivo")}.");
        }

        // DELETE: api/Usuario/5a7f9a1f-4b8c-4c9f-8d2b-6f8e7c1a9b0c
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(Guid id)
        {
            var usuario = await context.Usuario.FindAsync(id);
            if (usuario == null)
            {
                return NotFound("Usuario no encontrado.");
            }

            // Realiza el borrado lógico en lugar de físico
            usuario.EsActivo = false;
            context.Entry(usuario).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return NoContent();
        }
        public class UsuarioCreationDto
        {
            [Required(ErrorMessage = "Debe especificarse un tipo de identificacion.")]
            public int IdTipoIdentificacion { get; set; }

            [Required(ErrorMessage = "El numero de identificacion es obligatorio.")]
            public string NumeroIdentificacion { get; set; }

            [Required(ErrorMessage = "El correo electronico es obligatorio.")]
            [EmailAddress(ErrorMessage = "Formato de email invalido")]
            [StringLength(100, MinimumLength = 5, ErrorMessage = "El correo debe tener entre 5 y 100 caracteres.")]
            public string Email { get; set; }
        }
    }
}
