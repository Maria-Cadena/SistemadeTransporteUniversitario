using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Data;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Services;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;
        private readonly IEmailService _emailService; // Nuevo servicio para enviar emails

        // Configuración de seguridad
        private const int MAX_INTENTOS_FALLIDOS = 5;
        private const int MINUTOS_BLOQUEO = 30;

        public AuthController(
            Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext context,
            IConfiguration configuration,
            ILogger<AuthController> logger,
            IEmailService emailService) // Inyecta el nuevo servicio
        {
            this.context = context;
            _configuration = configuration;
            _logger = logger;
            _emailService = emailService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                // Verificar si ya existe el email
                var emailExiste = await context.Usuario
                    .AnyAsync(u => u.Email.ToLower() == request.Email.ToLower() && u.EsActivo);

                if (emailExiste)
                {
                    return Conflict(new { mensaje = "El email ya está registrado" });
                }

                // Crear usuario
                var usuario = new Usuario
                {
                    Id = Guid.NewGuid(),
                    Email = request.Email.ToLower(),
                    FechaRegistro = DateTime.UtcNow,
                    EsActivo = true,
                    IdPersona = request.IdPersona // Opcional, puede ser null
                };

                // Validar persona si se proporciona
                if (usuario.IdPersona.HasValue)
                {
                    var personaExiste = await context.PersonaSEGIP
                        .AnyAsync(p => p.Id == usuario.IdPersona.Value && !p.IsDeleted);

                    if (!personaExiste)
                    {
                        return BadRequest(new { mensaje = "La persona especificada no existe o ha sido eliminada" });
                    }
                }

                context.Usuario.Add(usuario);
                await context.SaveChangesAsync();

                // Crear autenticación con contraseña hasheada
                var autenticacion = new Autenticacion
                {
                    Id = Guid.NewGuid(),
                    IdUsuario = usuario.Id,
                    ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(request.Password, BCrypt.Net.BCrypt.GenerateSalt(12)),
                    IntentosFallidos = 0,
                    FechaBloqueo = null,
                    UltimoAcceso = null
                };

                context.Autenticacion.Add(autenticacion);
                await context.SaveChangesAsync();

                await transaction.CommitAsync();

                _logger.LogInformation("Usuario registrado exitosamente: {Email}", request.Email);

                return Ok(new
                {
                    mensaje = "Usuario registrado correctamente",
                    usuarioId = usuario.Id
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error al registrar usuario: {Email}", request.Email);
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Buscar usuario con su autenticación
                var usuario = await context.Usuario
                    .Include(u => u.Autenticacion)
                    .Include(u => u.Persona)
                    .Include(u => u.UsuarioRoles)
                        .ThenInclude(ur => ur.Rol)
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower() && u.EsActivo);

                if (usuario?.Autenticacion == null)
                {
                    _logger.LogWarning("Intento de login con email inexistente: {Email}", request.Email);
                    return Unauthorized(new { mensaje = "Credenciales inválidas" });
                }

                var auth = usuario.Autenticacion;

                // Verificar si está bloqueado
                if (auth.FechaBloqueo.HasValue && auth.FechaBloqueo.Value > DateTime.UtcNow)
                {
                    var tiempoRestante = auth.FechaBloqueo.Value - DateTime.UtcNow;
                    _logger.LogWarning("Intento de login en cuenta bloqueada: {Email}", request.Email);
                    return Unauthorized(new
                    {
                        mensaje = "Cuenta bloqueada temporalmente",
                        tiempoRestante = $"{tiempoRestante.Minutes} minutos"
                    });
                }

                // Verificar contraseña
                if (!BCrypt.Net.BCrypt.Verify(request.Password, auth.ContrasenaHash))
                {
                    // Incrementar intentos fallidos
                    auth.IntentosFallidos++;

                    if (auth.IntentosFallidos >= MAX_INTENTOS_FALLIDOS)
                    {
                        auth.FechaBloqueo = DateTime.UtcNow.AddMinutes(MINUTOS_BLOQUEO);
                        _logger.LogWarning("Cuenta bloqueada por intentos fallidos: {Email}", request.Email);
                    }

                    await context.SaveChangesAsync();

                    _logger.LogWarning("Intento de login fallido: {Email}, Intentos: {Intentos}",
                        request.Email, auth.IntentosFallidos);

                    return Unauthorized(new { mensaje = "Credenciales inválidas" });
                }

                // Login exitoso - resetear intentos fallidos y actualizar último acceso
                auth.IntentosFallidos = 0;
                auth.FechaBloqueo = null;
                auth.UltimoAcceso = DateTime.UtcNow;
                await context.SaveChangesAsync();

                // Generar token JWT
                var token = GenerateJwtToken(usuario);

                _logger.LogInformation("Login exitoso: {Email}", request.Email);

                return Ok(new
                {
                    mensaje = "Login exitoso",
                    token = token,
                    usuario = new
                    {
                        id = usuario.Id,
                        email = usuario.Email,
                        persona = usuario.Persona?.NombreCompleto,
                        roles = usuario.UsuarioRoles?.Select(ur => ur.Rol?.NombreRol).ToList() ?? new List<string>()
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en login: {Email}", request.Email);
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        [HttpPost("cambiar-password")]
        public async Task<IActionResult> CambiarPassword([FromBody] CambiarPasswordRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var usuario = await context.Usuario
                    .Include(u => u.Autenticacion)
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower() && u.EsActivo);

                if (usuario?.Autenticacion == null)
                {
                    return NotFound(new { mensaje = "Usuario no encontrado" });
                }

                // Verificar contraseña actual
                if (!BCrypt.Net.BCrypt.Verify(request.PasswordActual, usuario.Autenticacion.ContrasenaHash))
                {
                    return Unauthorized(new { mensaje = "Contraseña actual incorrecta" });
                }

                // Actualizar contraseña
                usuario.Autenticacion.ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(request.PasswordNueva, BCrypt.Net.BCrypt.GenerateSalt(12));
                await context.SaveChangesAsync();

                _logger.LogInformation("Contraseña cambiada exitosamente: {Email}", request.Email);

                return Ok(new { mensaje = "Contraseña actualizada correctamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar contraseña: {Email}", request.Email);
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        [HttpPost("desbloquear")]
        public async Task<IActionResult> DesbloquearCuenta([FromBody] DesbloquearRequest request)
        {
            try
            {
                var usuario = await context.Usuario
                    .Include(u => u.Autenticacion)
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

                if (usuario?.Autenticacion == null)
                {
                    return NotFound(new { mensaje = "Usuario no encontrado" });
                }

                // Resetear bloqueo
                usuario.Autenticacion.IntentosFallidos = 0;
                usuario.Autenticacion.FechaBloqueo = null;
                await context.SaveChangesAsync();

                _logger.LogInformation("Cuenta desbloqueada: {Email}", request.Email);

                return Ok(new { mensaje = "Cuenta desbloqueada correctamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al desbloquear cuenta: {Email}", request.Email);
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        // Endpoint de solicitud de recuperación de contraseña
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuario = await context.Usuario.FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

            // Se envía un mensaje genérico por seguridad, sin importar si el email existe
            if (usuario == null)
            {
                return Ok(new { mensaje = "Si el correo electrónico está registrado, recibirás un enlace para restablecer tu contraseña." });
            }

            // Generar token único para el restablecimiento
            var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            var expiry = DateTime.UtcNow.AddHours(2); // El token expira en 2 horas

            // Guardar el token en la base de datos, asociado al usuario
            var resetToken = new PasswordResetToken
            {
                Id = Guid.NewGuid(),
                IdUsuario = usuario.Id,
                Token = token,
                FechaCreacion = DateTime.UtcNow,
                FechaExpiracion = expiry,
                Usado = false
            };

            context.PasswordResetTokens.Add(resetToken);
            await context.SaveChangesAsync();

            // Construir el enlace de restablecimiento
            var resetLink = $"{_configuration["App:BaseUrl"]}/Account/ResetPassword?token={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(usuario.Email)}";

            // Enviar correo electrónico
            var emailSubject = "Restablecimiento de Contraseña para tu cuenta";
            var emailBody = $"Hola,\n\nPara restablecer tu contraseña, haz clic en el siguiente enlace:\n\n{resetLink}\n\nEste enlace expirará en 2 horas.\n\nSi no solicitaste este cambio, ignora este correo.\n\nSaludos.";

            await _emailService.SendEmailAsync(usuario.Email, emailSubject, emailBody);

            _logger.LogInformation("Enlace de recuperación de contraseña enviado a: {Email}", request.Email);

            return Ok(new { mensaje = "Si el correo electrónico está registrado, recibirás un enlace para restablecer tu contraseña." });
        }

        // Endpoint para restablecer la contraseña
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Buscar el token y el usuario
            var resetToken = await context.PasswordResetTokens
                .Include(t => t.Usuario)
                .FirstOrDefaultAsync(t => t.Token == request.Token && t.Usuario.Email.ToLower() == request.Email.ToLower());

            if (resetToken == null || resetToken.Usado || resetToken.FechaExpiracion < DateTime.UtcNow)
            {
                return BadRequest(new { mensaje = "El token es inválido o ha expirado." });
            }

            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                var autenticacion = await context.Autenticacion.FirstOrDefaultAsync(a => a.IdUsuario == resetToken.IdUsuario);

                if (autenticacion == null)
                {
                    await transaction.RollbackAsync();
                    return NotFound(new { mensaje = "Usuario no encontrado." });
                }

                // Actualizar la contraseña
                autenticacion.ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(request.PasswordNueva, BCrypt.Net.BCrypt.GenerateSalt(12));

                // Marcar el token como usado
                resetToken.Usado = true;

                // Reiniciar intentos fallidos
                autenticacion.IntentosFallidos = 0;
                autenticacion.FechaBloqueo = null;

                await context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Contraseña restablecida exitosamente para el usuario: {Email}", request.Email);

                return Ok(new { mensaje = "Contraseña restablecida correctamente." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error al restablecer la contraseña para el usuario: {Email}", request.Email);
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }
        private string GenerateJwtToken(Usuario usuario)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim("userId", usuario.Id.ToString()),
                new Claim("email", usuario.Email)
            };

            // Agregar roles si existen
            if (usuario.UsuarioRoles?.Any() == true)
            {
                foreach (var usuarioRol in usuario.UsuarioRoles)
                {
                    if (usuarioRol.Rol != null)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, usuarioRol.Rol.NombreRol));
                    }
                }
            }
            else
            {
                claims.Add(new Claim(ClaimTypes.Role, "User"));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured")));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public class ForgotPasswordRequest
        {
            [Required(ErrorMessage = "El email es obligatorio")]
            [EmailAddress(ErrorMessage = "Formato de email inválido")]
            public string Email { get; set; } = string.Empty;
        }

        public class ResetPasswordRequest
        {
            [Required(ErrorMessage = "El token es obligatorio")]
            public string Token { get; set; } = string.Empty;

            [Required(ErrorMessage = "El email es obligatorio")]
            [EmailAddress(ErrorMessage = "Formato de email inválido")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "La nueva contraseña es obligatoria")]
            [StringLength(255, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 255 caracteres")]
            [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]",
                ErrorMessage = "La contraseña debe contener al menos: 1 minúscula, 1 mayúscula, 1 número y 1 carácter especial")]
            public string PasswordNueva { get; set; } = string.Empty;
        }

        // DTOs
        public class RegisterRequest
        {
            [Required(ErrorMessage = "El email es obligatorio")]
            [EmailAddress(ErrorMessage = "Formato de email inválido")]
            [StringLength(100, MinimumLength = 5, ErrorMessage = "El email debe tener entre 5 y 100 caracteres")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "La contraseña es obligatoria")]
            [StringLength(255, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 255 caracteres")]
            [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]",
                ErrorMessage = "La contraseña debe contener al menos: 1 minúscula, 1 mayúscula, 1 número y 1 carácter especial")]
            public string Password { get; set; } = string.Empty;

            public Guid? IdPersona { get; set; }
        }

        public class LoginRequest
        {
            [Required(ErrorMessage = "El email es obligatorio")]
            [EmailAddress(ErrorMessage = "Formato de email inválido")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "La contraseña es obligatoria")]
            public string Password { get; set; } = string.Empty;
        }

        public class CambiarPasswordRequest
        {
            [Required(ErrorMessage = "El email es obligatorio")]
            [EmailAddress(ErrorMessage = "Formato de email inválido")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "La contraseña actual es obligatoria")]
            public string PasswordActual { get; set; } = string.Empty;

            [Required(ErrorMessage = "La nueva contraseña es obligatoria")]
            [StringLength(255, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 255 caracteres")]
            [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]",
                ErrorMessage = "La contraseña debe contener al menos: 1 minúscula, 1 mayúscula, 1 número y 1 carácter especial")]
            public string PasswordNueva { get; set; } = string.Empty;
        }

        public class DesbloquearRequest
        {
            [Required(ErrorMessage = "El email es obligatorio")]
            [EmailAddress(ErrorMessage = "Formato de email inválido")]
            public string Email { get; set; } = string.Empty;
        }
    }
}
