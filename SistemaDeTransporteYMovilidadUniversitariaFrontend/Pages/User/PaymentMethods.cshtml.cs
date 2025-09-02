//using System.Net.Sockets;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

//namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.User
//{
//    public class PaymentMethodsModel : PageModel
//    {
//        private readonly HttpClient _httpClient;

//        public List<MetodoPagoUsuario> MetodosPago { get; set; } = new();
//        public List<TransaccionPago> Transacciones { get; set; } = new();
//        public decimal GastoMensual { get; set; }

//        public PaymentMethodsModel(IHttpClientFactory httpClientFactory)
//        {
//            _httpClient = httpClientFactory.CreateClient("API");
//        }

//        public async Task<IActionResult> OnGetAsync()
//        {
//            try
//            {
//                var usuarioId = HttpContext.Session.GetInt32("UsuarioId") ?? 1; // Temporal

//                // Obtener métodos de pago del usuario
//                var metodosResponse = await _httpClient.GetAsync($"api/MetodoPagoUsuario/usuario/{usuarioId}");
//                if (metodosResponse.IsSuccessStatusCode)
//                {
//                    MetodosPago = await metodosResponse.Content.ReadFromJsonAsync<List<MetodoPagoUsuario>>() ?? new();
//                }

//                // Obtener transacciones del usuario
//                var transaccionesResponse = await _httpClient.GetAsync($"api/TransaccionPago/usuario/{usuarioId}");
//                if (transaccionesResponse.IsSuccessStatusCode)
//                {
//                    Transacciones = await transaccionesResponse.Content.ReadFromJsonAsync<List<TransaccionPago>>() ?? new();
//                }

//                // Calcular gasto mensual
//                var inicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
//                GastoMensual = Transacciones
//                    .Where(t => t.FechaTransaccion >= inicioMes && t.EstadoTransaccion == "Completada")
//                    .Sum(t => t.MontoTransaccion);

//                return Page();
//            }
//            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
//            {
//                ModelState.AddModelError(string.Empty, "El servicio API no está disponible. Por favor intente de nuevo");
//                return Page();
//            }
//            catch (Exception)
//            {
//                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar los métodos de pago");
//                return Page();
//            }
//        }
//    }
//}
