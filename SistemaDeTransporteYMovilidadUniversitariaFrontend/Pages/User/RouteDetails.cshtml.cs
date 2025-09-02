using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.User
{
    public class RouteDetailsModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public Ruta? Ruta { get; set; }
        public List<RutaParada> Paradas { get; set; } = new();
        public List<HorarioRecurrente> Horarios { get; set; } = new();
        public Tarifa? Tarifa { get; set; }

        public RouteDetailsModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                // Obtener información de la ruta
                var rutaResponse = await _httpClient.GetAsync($"api/Ruta/{id}");
                if (rutaResponse.IsSuccessStatusCode)
                {
                    var rutas = await rutaResponse.Content.ReadFromJsonAsync<List<Ruta>>();
                    Ruta = rutas?.FirstOrDefault();
                }

                // Obtener paradas de la ruta
                var paradasResponse = await _httpClient.GetAsync($"api/RutaParada/ruta/{id}");
                if (paradasResponse.IsSuccessStatusCode)
                {
                    Paradas = await paradasResponse.Content.ReadFromJsonAsync<List<RutaParada>>() ?? new();
                }

                // Obtener horarios
                var horariosResponse = await _httpClient.GetAsync($"api/HorarioRecurrente/ruta/{id}");
                if (horariosResponse.IsSuccessStatusCode)
                {
                    Horarios = await horariosResponse.Content.ReadFromJsonAsync<List<HorarioRecurrente>>() ?? new();
                }

                // Obtener tarifa
                var tarifaResponse = await _httpClient.GetAsync($"api/Tarifa/ruta/{id}");
                if (tarifaResponse.IsSuccessStatusCode)
                {
                    var tarifas = await tarifaResponse.Content.ReadFromJsonAsync<List<Tarifa>>();
                    Tarifa = tarifas?.FirstOrDefault();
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
                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar los detalles de la ruta");
                return Page();
            }
        }
    }
}
