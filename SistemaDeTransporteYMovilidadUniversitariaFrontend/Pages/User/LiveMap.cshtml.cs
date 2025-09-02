//using System.Net.Sockets;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

//namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.User
//{
//    public class LiveMapModel : PageModel
//    {
//        private readonly HttpClient _httpClient;

//        public List<Vehiculo> VehiculosActivos { get; set; } = new();
//        public List<Ruta> Rutas { get; set; } = new();
//        public List<Parada> Paradas { get; set; } = new();

//        public LiveMapModel(IHttpClientFactory httpClientFactory)
//        {
//            _httpClient = httpClientFactory.CreateClient("API");
//        }

//        public async Task<IActionResult> OnGetAsync()
//        {
//            try
//            {
//                // Obtener vehículos activos
//                var vehiculosResponse = await _httpClient.GetAsync("api/Vehiculo/activos");
//                if (vehiculosResponse.IsSuccessStatusCode)
//                {
//                    VehiculosActivos = await vehiculosResponse.Content.ReadFromJsonAsync<List<Vehiculo>>() ?? new();
//                }

//                // Obtener rutas
//                var rutasResponse = await _httpClient.GetAsync("api/Ruta");
//                if (rutasResponse.IsSuccessStatusCode)
//                {
//                    Rutas = await rutasResponse.Content.ReadFromJsonAsync<List<Ruta>>() ?? new();
//                }

//                // Obtener paradas
//                var paradasResponse = await _httpClient.GetAsync("api/Parada");
//                if (paradasResponse.IsSuccessStatusCode)
//                {
//                    Paradas = await paradasResponse.Content.ReadFromJsonAsync<List<Parada>>() ?? new();
//                }

//                return Page();
//            }
//            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
//            {
//                ModelState.AddModelError(string.Empty, "El servicio API no está disponible. Por favor intente de nuevo");
//                return Page();
//            }
//            catch (Exception)
//            {
//                ModelState.AddModelError(string.Empty, "Ocurrió un error");
//                return Page();
//            }
//        }
//    }
//}
