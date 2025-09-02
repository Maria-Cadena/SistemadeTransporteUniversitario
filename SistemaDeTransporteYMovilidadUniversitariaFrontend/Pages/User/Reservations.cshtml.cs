//using System.Net.Sockets;
//using System.Net;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;

//namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.User
//{
//    public class ReservationsModel : PageModel
//    {
//        private readonly HttpClient _httpClient;

//        public List<ReservaViaje> Reservas { get; set; } = new();
//        public int ReservasActivas { get; set; }
//        public int ReservasCompletadas { get; set; }
//        public int ReservasPendientes { get; set; }
//        public int ReservasCanceladas { get; set; }

//        public ReservationsModel(IHttpClientFactory httpClientFactory)
//        {
//            _httpClient = httpClientFactory.CreateClient("API");
//        }

//        public async Task<IActionResult> OnGetAsync()
//        {
//            try
//            {
//                var response = await _httpClient.GetAsync("api/ReservaViaje");
//                if (response.IsSuccessStatusCode)
//                {
//                    Reservas = await response.Content.ReadFromJsonAsync<List<ReservaViaje>>();

//                    if (Reservas != null)
//                    {
//                        // Calcular estadísticas
//                        ReservasActivas = Reservas.Count(r => r.Estado == "activa");
//                        ReservasCompletadas = Reservas.Count(r => r.Estado == "completada");
//                        ReservasPendientes = Reservas.Count(r => r.Estado == "pendiente");
//                        ReservasCanceladas = Reservas.Count(r => r.Estado == "cancelada");
//                    }

//                    return Page();
//                }

//                if (response.StatusCode == HttpStatusCode.NotFound)
//                {
//                    return NotFound();
//                }

//                return StatusCode((int)response.StatusCode);
//            }
//            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
//            {
//                ModelState.AddModelError(string.Empty, "El servicio API no está disponible. Por favor intente de nuevo");
//                return Page();
//            }
//            catch (Exception)
//            {
//                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar las reservas");
//                return Page();
//            }
//        }
//    }
//}
