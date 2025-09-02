using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly HttpClient _httpClient;

        [BindProperty]
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres")]
        public string FirstName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "El apellido debe tener entre 2 y 50 caracteres")]
        public string LastName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [StringLength(20, ErrorMessage = "El numero de identificacion no puede exceder 20 caracteres")]
        public string? NumeroIdentificacion { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Confirma tu contraseña")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [BindProperty]
        [Range(typeof(bool), "true", "true", ErrorMessage = "Debes aceptar los términos y condiciones")]
        public bool AcceptTerms { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        public RegisterModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public void OnGet()
        {
            // Página de registro
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var registerData = new
                {
                    Email = Email,
                    Password = Password,
                    FirstName = FirstName,
                    LastName = LastName,
                    NumeroIdentificaicon = NumeroIdentificacion
                };

                var response = await _httpClient.PostAsJsonAsync("api/Auth/registrar", registerData);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    SuccessMessage = "¡Cuenta creada exitosamente! Se ha creado tu perfil automáticamente. Ya puedes iniciar sesión.";

                    // Limpiar el formulario
                    FirstName = LastName = Email = Password = ConfirmPassword = string.Empty;
                    NumeroIdentificacion = null;
                    AcceptTerms = false;
                    return Page();
                }
                else if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    ErrorMessage = "Ya existe una cuenta con este correo electrónico.";
                    return Page();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ErrorMessage = "Error al crear la cuenta. Intenta nuevamente.";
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
