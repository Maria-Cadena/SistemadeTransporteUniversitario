using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly HttpClient _httpClient;

        [BindProperty]
        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public bool RememberMe { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public LoginModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public void OnGet()
        {
            // Página de login
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var loginData = new
                {
                    Email = Email,
                    Password = Password,
                    RememberMe = RememberMe
                };

                var response = await _httpClient.PostAsJsonAsync("api/Auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

                    if (loginResponse != null)
                    {
                        HttpContext.Session.SetString("UserId", loginResponse.UserId.ToString());
                        HttpContext.Session.SetString("UserEmail", loginResponse.Email);
                        HttpContext.Session.SetString("UserName", loginResponse.NombreCompleto ?? "Usuario");
                        HttpContext.Session.SetString("UserType", loginResponse.TipoUsuario ?? "Usuario");
                        HttpContext.Session.SetString("AuthToken", loginResponse.Token);
                        HttpContext.Session.SetString("TokenExpiration", loginResponse.FechaExpiracion.ToString());

                        return loginResponse.TipoUsuario switch
                        {
                            "Administrador" or "Personal_Administrativo" => RedirectToPage("/Admin/AdminDashboard"),
                            "Gestor_Flota" or "Fleet_Manager" => RedirectToPage("/FleetManager/Dashboard"),
                            "Conductor" => RedirectToPage("/Driver/Dashboard"),
                            _ => RedirectToPage("/User/Dashboard")
                        };
                    }

                    return RedirectToPage("/User/Dashboard");
                }
                else if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    ErrorMessage = "Credenciales incorrectas. Verifica tu correo y contraseña.";
                    return Page();
                }
                else
                {
                    ErrorMessage = "Error en el servidor. Intenta nuevamente.";
                    return Page();
                }
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ErrorMessage = "El servicio no está disponible. Por favor intenta de nuevo.";
                return Page();
            }
            catch (Exception)
            {
                ErrorMessage = "Ocurrió un error inesperado. Intenta nuevamente.";
                return Page();
            }
        }
    }

    public class LoginResponseDto
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string TipoUsuario { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime FechaExpiracion { get; set; }
    }
}
