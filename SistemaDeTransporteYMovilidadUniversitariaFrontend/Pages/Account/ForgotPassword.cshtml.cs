using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly HttpClient _httpClient;

        [BindProperty]
        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string Email { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        public ForgotPasswordModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public void OnGet()
        {
           
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var forgotPasswordData = new
                {
                    Email = Email
                };

                var response = await _httpClient.PostAsJsonAsync("api/Auth/forgot-password", forgotPasswordData);

                if (response.IsSuccessStatusCode)
                {
                    SuccessMessage = "Si el correo electrónico está registrado, recibirás un enlace para restablecer tu contraseña en los próximos minutos.";
                    Email = string.Empty; // Limpiar el campo
                    return Page();
                }
                else if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    // Por seguridad, no revelamos si el email existe o no
                    SuccessMessage = "Si el correo electrónico está registrado, recibirás un enlace para restablecer tu contraseña en los próximos minutos.";
                    Email = string.Empty;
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
}
