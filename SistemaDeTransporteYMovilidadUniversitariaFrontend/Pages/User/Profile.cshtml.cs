using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.User
{
    public class ProfileModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public Usuario? Usuario { get; set; }
        public int TotalViajes { get; set; }
        public int PuntosAcumulados { get; set; }
        public decimal CalificacionPromedio { get; set; }

        public ProfileModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                // Obtener información del usuario (simulado con ID 1)
                var response = await _httpClient.GetAsync("api/Usuario/1");
                if (response.IsSuccessStatusCode)
                {
                    Usuario = await response.Content.ReadFromJsonAsync<Usuario>();
                }

                // Obtener estadísticas del usuario
                await LoadUserStats();

                return Page();
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ModelState.AddModelError(string.Empty, "El servicio API no está disponible. Por favor intente de nuevo");
                return Page();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar el perfil");
                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                // Implementar actualización del perfil
                // var response = await _httpClient.PutAsJsonAsync("api/Usuario/1", Usuario);

                return RedirectToPage();
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ModelState.AddModelError(string.Empty, "El servicio API no está disponible. Por favor intente de nuevo");
                return Page();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el perfil");
                return Page();
            }
        }

        private async Task LoadUserStats()
        {
            try
            {
                // Cargar estadísticas del usuario (simuladas)
                TotalViajes = 25;
                PuntosAcumulados = 1250;
                CalificacionPromedio = 4.8m;
            }
            catch (Exception)
            {
                // Valores por defecto en caso de error
                TotalViajes = 0;
                PuntosAcumulados = 0;
                CalificacionPromedio = 0;
            }
        }
    }
}
