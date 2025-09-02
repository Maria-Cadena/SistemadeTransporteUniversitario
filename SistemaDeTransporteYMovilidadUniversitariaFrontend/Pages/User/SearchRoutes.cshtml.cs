//using System.Net.Sockets;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

//namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.User
//{
//    public class SearchRoutesModel : PageModel
//    {
//        private readonly HttpClient _httpClient;

//        public List<Ruta> Rutas { get; set; } = new();
//        public List<Ruta> RutasPopulares { get; set; } = new();

//        [BindProperty(SupportsGet = true)]
//        public string? Origen { get; set; }

//        [BindProperty(SupportsGet = true)]
//        public string? Destino { get; set; }

//        public SearchRoutesModel(IHttpClientFactory httpClientFactory)
//        {
//            _httpClient = httpClientFactory.CreateClient("API");
//        }

//        public async Task<IActionResult> OnGetAsync()
//        {
//            try
//            {
//                // Cargar rutas populares siempre
//                await LoadPopularRoutes();

//                // Si hay criterios de búsqueda, buscar rutas específicas
//                if (!string.IsNullOrEmpty(Origen) || !string.IsNullOrEmpty(Destino))
//                {
//                    await SearchRoutes();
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
//                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar las rutas");
//                return Page();
//            }
//        }

//        private async Task LoadPopularRoutes()
//        {
//            var response = await _httpClient.GetAsync("api/Ruta");
//            if (response.IsSuccessStatusCode)
//            {
//                var todasLasRutas = await response.Content.ReadFromJsonAsync<List<Ruta>>();
//                if (todasLasRutas != null)
//                {
//                    // Simular rutas populares (en producción esto vendría de estadísticas reales)
//                    RutasPopulares = todasLasRutas.Take(6).ToList();
//                }
//            }
//        }

//        private async Task SearchRoutes()
//        {
//            var response = await _httpClient.GetAsync("api/Ruta");
//            if (response.IsSuccessStatusCode)
//            {
//                var todasLasRutas = await response.Content.ReadFromJsonAsync<List<Ruta>>();
//                if (todasLasRutas != null)
//                {
//                    // Filtrar rutas basado en criterios de búsqueda
//                    Rutas = todasLasRutas.Where(r =>
//                        (string.IsNullOrEmpty(Origen) || r.Nombre.Contains(Origen, StringComparison.OrdinalIgnoreCase) ||
//                         r.Descripcion.Contains(Origen, StringComparison.OrdinalIgnoreCase)) &&
//                        (string.IsNullOrEmpty(Destino) || r.Nombre.Contains(Destino, StringComparison.OrdinalIgnoreCase) ||
//                         r.Descripcion.Contains(Destino, StringComparison.OrdinalIgnoreCase))
//                    ).ToList();
//                }
//            }
//        }
//    }
//}
