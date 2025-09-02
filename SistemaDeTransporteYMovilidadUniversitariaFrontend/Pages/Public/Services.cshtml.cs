using System.Net.Http;
using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Public
{
    public class ServicesModel : PageModel
    {
        private readonly HttpClient _httpClient;

        // Statistics for display
        public int TotalUniversidades { get; set; }
        public int TotalEstudiantes { get; set; }
        public int TotalRutas { get; set; }
        public int ViajesCompletados { get; set; }

        public ServicesModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGet()
        {
            try
            {
                // Obtener el total de universidades
                var universidadesResponse = await _httpClient.GetAsync("api/Universidad/count");
                if (universidadesResponse.IsSuccessStatusCode)
                {
                    TotalUniversidades = await universidadesResponse.Content.ReadFromJsonAsync<int>();
                }

                // Obtener el total de estudiantes
                var estudiantesResponse = await _httpClient.GetAsync("api/Estudiante/count");
                if (estudiantesResponse.IsSuccessStatusCode)
                {
                    TotalEstudiantes = await estudiantesResponse.Content.ReadFromJsonAsync<int>();
                }

                // Obtener el total de rutas
                var rutasResponse = await _httpClient.GetAsync("api/Ruta/count");
                if (rutasResponse.IsSuccessStatusCode)
                {
                    TotalRutas = await rutasResponse.Content.ReadFromJsonAsync<int>();
                }

                // Obtener el total de viajes completados
                var viajesResponse = await _httpClient.GetAsync("api/Viaje/completados/count");
                if (viajesResponse.IsSuccessStatusCode)
                {
                    ViajesCompletados = await viajesResponse.Content.ReadFromJsonAsync<int>();
                }
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ModelState.AddModelError(string.Empty, "El servicio API no está disponible. Los datos mostrados podrían no ser actuales.");
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar la información. Los datos mostrados podrían no ser actuales.");
            }

            // Los valores se mantendrán en 0 o en sus valores predeterminados si las llamadas fallan.
            return Page();
        }
    }
}
