using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Dashboard
{
    public class ProfileModel : PageModel
    {
        private readonly HttpClient _httpClient;

        // Información Personal
        [BindProperty]
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string FirstName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string LastName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Phone(ErrorMessage = "Formato de teléfono inválido")]
        public string? Phone { get; set; }

        [BindProperty]
        [StringLength(500, ErrorMessage = "La biografía no puede exceder 500 caracteres")]
        public string? Biography { get; set; }

        // Cambio de Contraseña
        [BindProperty]
        [Required(ErrorMessage = "La contraseña actual es obligatoria")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "La nueva contraseña es obligatoria")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Confirma la nueva contraseña")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Las contraseñas no coinciden")]
        public string ConfirmNewPassword { get; set; } = string.Empty;

        // Propiedades de solo lectura
        public UsuarioPerfil? Usuario { get; set; }
        public List<MetodoPagoUsuario> MetodosPago { get; set; } = new();
        public List<SuscripcionRuta> SuscripcionesRutas { get; set; } = new();
        public int? TotalViajes { get; set; }
        public decimal? TotalGastado { get; set; }
        public double? CalificacionPromedio { get; set; }
        public int? SuscripcionesActivas { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        public ProfileModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                // Obtener ID del usuario de la sesión
                var userId = "user-guid-here"; // Reemplazar con el ID real del usuario autenticado

                // Cargar información del usuario
                var userResponse = await _httpClient.GetAsync($"api/Usuario/{userId}");
                if (userResponse.IsSuccessStatusCode)
                {
                    Usuario = await userResponse.Content.ReadFromJsonAsync<UsuarioPerfil>();
                    if (Usuario != null)
                    {
                        FirstName = Usuario.FirstName;
                        LastName = Usuario.LastName;
                        Email = Usuario.Email;
                        Phone = Usuario.Phone;
                        Biography = Usuario.Biography;
                    }
                }

                // Cargar métodos de pago
                var paymentResponse = await _httpClient.GetAsync($"api/MetodoPagoUsuario/usuario/{userId}");
                if (paymentResponse.IsSuccessStatusCode)
                {
                    MetodosPago = await paymentResponse.Content.ReadFromJsonAsync<List<MetodoPagoUsuario>>() ?? new();
                }

                // Cargar suscripciones
                var subscriptionResponse = await _httpClient.GetAsync($"api/SuscripcionRuta/usuario/{userId}");
                if (subscriptionResponse.IsSuccessStatusCode)
                {
                    SuscripcionesRutas = await subscriptionResponse.Content.ReadFromJsonAsync<List<SuscripcionRuta>>() ?? new();
                }

                // Cargar estadísticas (datos de ejemplo)
                TotalViajes = 25;
                TotalGastado = 125.50m;
                CalificacionPromedio = 4.7;
                SuscripcionesActivas = SuscripcionesRutas.Count(s => s.Activa);

                return Page();
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ErrorMessage = "El servicio no está disponible. Por favor intenta de nuevo.";
                return Page();
            }
            catch (Exception)
            {
                ErrorMessage = "Ocurrió un error inesperado.";
                return Page();
            }
        }

        public async Task<IActionResult> OnPostUpdateProfileAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync(); // Recargar datos
                return Page();
            }

            try
            {
                var userId = "user-guid-here"; // Reemplazar con el ID real del usuario autenticado

                var updateData = new
                {
                    FirstName = FirstName,
                    LastName = LastName,
                    Email = Email,
                    Phone = Phone,
                    Biography = Biography
                };

                var response = await _httpClient.PutAsJsonAsync($"api/Usuario/{userId}", updateData);

                if (response.IsSuccessStatusCode)
                {
                    SuccessMessage = "Perfil actualizado correctamente.";
                }
                else
                {
                    ErrorMessage = "Error al actualizar el perfil.";
                }

                await OnGetAsync(); // Recargar datos
                return Page();
            }
            catch (Exception)
            {
                ErrorMessage = "Ocurrió un error inesperado.";
                await OnGetAsync();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostChangePasswordAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            try
            {
                var userId = "user-guid-here";

                var changePasswordData = new
                {
                    CurrentPassword = CurrentPassword,
                    NewPassword = NewPassword
                };

                var response = await _httpClient.PostAsJsonAsync($"api/Auth/change-password/{userId}", changePasswordData);

                if (response.IsSuccessStatusCode)
                {
                    SuccessMessage = "Contraseña cambiada correctamente.";
                    // Limpiar campos de contraseña
                    CurrentPassword = NewPassword = ConfirmNewPassword = string.Empty;
                }
                else if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    ErrorMessage = "La contraseña actual es incorrecta.";
                }
                else
                {
                    ErrorMessage = "Error al cambiar la contraseña.";
                }

                await OnGetAsync();
                return Page();
            }
            catch (Exception)
            {
                ErrorMessage = "Ocurrió un error inesperado.";
                await OnGetAsync();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostUploadPhotoAsync(IFormFile profilePhoto)
        {
            if (profilePhoto == null || profilePhoto.Length == 0)
            {
                return new JsonResult(new { success = false, message = "No se seleccionó ningún archivo" });
            }

            try
            {
                // Aquí implementarías la lógica para subir la foto
                // Por ejemplo, usando Vercel Blob o otro servicio de almacenamiento

                return new JsonResult(new { success = true, message = "Foto actualizada correctamente" });
            }
            catch (Exception)
            {
                return new JsonResult(new { success = false, message = "Error al subir la foto" });
            }
        }
    }

    public class UsuarioPerfil
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string NombreCompleto => $"{FirstName} {LastName}";
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Biography { get; set; }
        public string? UrlFotoPerfil { get; set; }
        public DateTime FechaRegistro { get; set; }
    }

    public class MetodoPagoUsuario
    {
        public long Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Icono { get; set; } = "credit-card";
        public bool EsPrincipal { get; set; }
    }

    public class SuscripcionRuta
    {
        public long Id { get; set; }
        public string NombreRuta { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public bool Activa { get; set; }
    }
}
