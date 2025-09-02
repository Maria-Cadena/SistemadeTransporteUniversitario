using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _httpClient;
        public List<Ruta> RutasDestacadas { get; set; } = new();
        public int TotalRutas { get; set; }
        public int TotalParadas { get; set; }
        public int TotalUsuarios { get; set; }
        public double PorcentajePuntualidad { get; set; } // Nueva propiedad

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                // Paso 1: Intentar obtener las rutas populares por número de pasajeros.
                var rutasPopularesResponse = await _httpClient.GetAsync("api/PasajeroViaje/rutaspopulares");
                var rutasPopularesData = new List<dynamic>();

                if (rutasPopularesResponse.IsSuccessStatusCode)
                {
                    rutasPopularesData = await rutasPopularesResponse.Content.ReadFromJsonAsync<List<dynamic>>() ?? new List<dynamic>();
                }

                // Lógica de respaldo: Si no hay rutas populares, obtener las primeras 4 rutas de la base de datos.
                if (rutasPopularesData == null || !rutasPopularesData.Any())
                {
                    var todasLasRutasResponse = await _httpClient.GetAsync("api/Ruta");
                    if (todasLasRutasResponse.IsSuccessStatusCode)
                    {
                        var todasLasRutas = await todasLasRutasResponse.Content.ReadFromJsonAsync<List<Ruta>>() ?? new List<Ruta>();
                        RutasDestacadas = todasLasRutas.Take(4).ToList();
                    }
                }
                else
                {
                    // Si hay rutas populares, obtener sus detalles completos
                    var destacadas = new List<Ruta>();
                    foreach (var item in rutasPopularesData)
                    {
                        int idRuta = item.IdRuta;
                        var rutaResponse = await _httpClient.GetAsync($"api/Ruta/{idRuta}");
                        if (rutaResponse.IsSuccessStatusCode)
                        {
                            var ruta = await rutaResponse.Content.ReadFromJsonAsync<Ruta>();
                            if (ruta != null)
                            {
                                destacadas.Add(ruta);
                            }
                        }
                    }
                    RutasDestacadas = destacadas;
                }

                // Obtener el total de rutas
                var totalRutasResponse = await _httpClient.GetAsync("api/Ruta/count");
                if (totalRutasResponse.IsSuccessStatusCode)
                {
                    TotalRutas = await totalRutasResponse.Content.ReadFromJsonAsync<int>();
                }

                // Obtener el total de paradas
                var totalParadasResponse = await _httpClient.GetAsync("api/Parada/count");
                if (totalParadasResponse.IsSuccessStatusCode)
                {
                    TotalParadas = await totalParadasResponse.Content.ReadFromJsonAsync<int>();
                }

                // Obtener el total de usuarios
                var totalUsuariosResponse = await _httpClient.GetAsync("api/Usuario/count");
                if (totalUsuariosResponse.IsSuccessStatusCode)
                {
                    TotalUsuarios = await totalUsuariosResponse.Content.ReadFromJsonAsync<int>();
                }

                // Obtener el porcentaje de puntualidad del nuevo endpoint
                var puntualidadResponse = await _httpClient.GetAsync("api/Viaje/puntualidad");
                if (puntualidadResponse.IsSuccessStatusCode)
                {
                    PorcentajePuntualidad = await puntualidadResponse.Content.ReadFromJsonAsync<double>();
                }

                return Page();
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ModelState.AddModelError(string.Empty, "El servicio API no está disponible. Por favor, intente de nuevo.");
                TotalRutas = 0;
                TotalParadas = 0;
                TotalUsuarios = 0;
                PorcentajePuntualidad = 0;
                return Page();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar la información.");
                TotalRutas = 0;
                TotalParadas = 0;
                TotalUsuarios = 0;
                PorcentajePuntualidad = 0;
                return Page();
            }
        }
    }
}
