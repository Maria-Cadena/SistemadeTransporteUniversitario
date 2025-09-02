using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Dashboard;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.User
{
    public class NotificationsModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public List<SuscripcionRuta> SuscripcionesRuta { get; set; } = new();

        public NotificationsModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                var usuarioId = HttpContext.Session.GetInt32("UsuarioId") ?? 1; // Temporal


                // Obtener suscripciones a rutas
                var suscripcionesResponse = await _httpClient.GetAsync($"api/SuscripcionRuta/usuario/{usuarioId}");
                if (suscripcionesResponse.IsSuccessStatusCode)
                {
                    SuscripcionesRuta = await suscripcionesResponse.Content.ReadFromJsonAsync<List<SuscripcionRuta>>() ?? new();
                }

                return Page();
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ModelState.AddModelError(string.Empty, "El servicio API no está disponible. Por favor intente de nuevo");
                return Page();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar las notificaciones");
                return Page();
            }
        }
    }
}
