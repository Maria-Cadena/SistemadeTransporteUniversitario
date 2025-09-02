using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Account
{
    public class ResetPasswordModel : PageModel
    {
        private readonly HttpClient _httpClient;

        [BindProperty(SupportsGet = true)]
        public string Token { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "La nueva contraseña es obligatoria.")]
        [StringLength(255, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 255 caracteres.")]
        [DataType(DataType.Password)]
        public string NuevaContrasena { get; set; } = string.Empty;

        [BindProperty]
        [DataType(DataType.Password)]
        [Compare("NuevaContrasena", ErrorMessage = "La nueva contraseña y la confirmación no coinciden.")]
        public string ConfirmarContrasena { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        public ResetPasswordModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public void OnGet()
        {
            if (string.IsNullOrEmpty(Token) || string.IsNullOrEmpty(Email))
            {
                ErrorMessage = "El enlace de restablecimiento es inválido. Intenta nuevamente.";
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Token) || string.IsNullOrEmpty(Email))
            {
                ErrorMessage = "El enlace de restablecimiento es inválido.";
                return Page();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var resetPasswordData = new
            {
                Token = Token,
                Email = Email,
                PasswordNueva = NuevaContrasena
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Auth/reset-password", resetPasswordData);

                if (response.IsSuccessStatusCode)
                {
                    SuccessMessage = "Tu contraseña ha sido restablecida exitosamente. Ahora puedes iniciar sesión.";
                    return Page();
                }
                else
                {
                    var errorContent = await response.Content.ReadFromJsonAsync<dynamic>();
                    ErrorMessage = errorContent?.mensaje?.ToString() ?? "Error al restablecer la contraseña. El enlace puede ser inválido o haber expirado.";
                    return Page();
                }
            }
            catch (Exception)
            {
                ErrorMessage = "Ocurrió un error inesperado. Intenta nuevamente.";
                return Page();
            }
        }
    }
}
