//using System.Net.Sockets;
//using System.Net;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

//namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.User
//{
//    public class TripHistoryModel : PageModel
//    {
//        private readonly HttpClient _httpClient;

//        public List<Viaje> Viajes { get; set; } = new();
//        public int TotalViajes { get; set; }
//        public decimal TotalGastado { get; set; }
//        public string TiempoTotal { get; set; } = "0h 0m";
//        public string RutaFavorita { get; set; } = "N/A";

//        public TripHistoryModel(IHttpClientFactory httpClientFactory)
//        {
//            _httpClient = httpClientFactory.CreateClient("API");
//        }

//        public async Task<IActionResult> OnGetAsync()
//        {
//            try
//            {
//                var response = await _httpClient.GetAsync("api/Viaje");
//                if (response.IsSuccessStatusCode)
//                {
//                    Viajes = await response.Content.ReadFromJsonAsync<List<Viaje>>();

//                    if (Viajes != null)
//                    {
//                        // Calcular estadísticas
//                        TotalViajes = Viajes.Count;
//                        TotalGastado = Viajes.Sum(v => v.Mon);

//                        var tiempoTotalMinutos = Viajes.Sum(v => v.DuracionReal);
//                        var horas = tiempoTotalMinutos / 60;
//                        var minutos = tiempoTotalMinutos % 60;
//                        TiempoTotal = $"{horas}h {minutos}m";

//                        // Ruta más frecuente
//                        var rutaMasFrecuente = Viajes
//                            .GroupBy(v => v.Ruta?.Nombre)
//                            .OrderByDescending(g => g.Count())
//                            .FirstOrDefault();

//                        RutaFavorita = rutaMasFrecuente?.Key ?? "N/A";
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
//                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar el historial de viajes");
//                return Page();
//            }
//        }
//    }
//}
