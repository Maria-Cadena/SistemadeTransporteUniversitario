//using System.Net.Sockets;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

//namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Admin
//{
//    public class PlatformMonitoringModel : PageModel
//    {
//        private readonly HttpClient _httpClient;

//        public int VehiculosEnRuta { get; set; }
//        public int RutasActivas { get; set; }
//        public int TotalRutas { get; set; }
//        public int PasajerosActivos { get; set; }
//        public int AlertasActivas { get; set; }
//        public List<Ruta> RutasEnOperacion { get; set; } = new();
//        public List<Vehiculo> VehiculosOperativos { get; set; } = new();
//        public Dictionary<int, int> VehiculosPorRuta { get; set; } = new();
//        public List<AlertaMonitoreo> AlertasSistema { get; set; } = new();

//        public PlatformMonitoringModel(IHttpClientFactory httpClientFactory)
//        {
//            _httpClient = httpClientFactory.CreateClient("API");
//        }

//        public async Task<IActionResult> OnGetAsync()
//        {
//            try
//            {
//                // Obtener rutas
//                var rutasResponse = await _httpClient.GetAsync("api/Ruta");
//                if (rutasResponse.IsSuccessStatusCode)
//                {
//                    var rutas = await rutasResponse.Content.ReadFromJsonAsync<List<Ruta>>() ?? new List<Ruta>();
//                    TotalRutas = rutas.Count;
//                    RutasEnOperacion = rutas.Where(r => r.EsActiva).Take(5).ToList();
//                    RutasActivas = RutasEnOperacion.Count;
//                }

//                // Obtener vehículos
//                var vehiculosResponse = await _httpClient.GetAsync("api/Vehiculo");
//                if (vehiculosResponse.IsSuccessStatusCode)
//                {
//                    var vehiculos = await vehiculosResponse.Content.ReadFromJsonAsync<List<Vehiculo>>() ?? new List<Vehiculo>();
//                    VehiculosOperativos = vehiculos.Where(v => v.Estado == "Operativo" || v.Estado == "En_Parada").Take(6).ToList();
//                    VehiculosEnRuta = vehiculos.Count(v => v.Estado == "Operativo");
//                }

//                // Obtener viajes activos
//                var viajesResponse = await _httpClient.GetAsync("api/Viaje");
//                if (viajesResponse.IsSuccessStatusCode)
//                {
//                    var viajes = await viajesResponse.Content.ReadFromJsonAsync<List<Viaje>>() ?? new List<Viaje>();
//                    var viajesActivos = viajes.Where(v => v.EstadoViaje == "En_Progreso").ToList();
//                    PasajerosActivos = viajesActivos.Sum(v => v.NumeroPasajeros);

//                    // Contar vehículos por ruta
//                    VehiculosPorRuta = viajesActivos.GroupBy(v => v.IdRuta)
//                                                  .ToDictionary(g => g.Key, g => g.Count());
//                }

//                // Generar alertas simuladas
//                AlertasSistema = new List<AlertaMonitoreo>
//                {
//                    new AlertaMonitoreo
//                    {
//                        Titulo = "Vehículo con Retraso",
//                        Descripcion = "Bus #123 presenta 15 minutos de retraso en Ruta A",
//                        Prioridad = "Alta",
//                        Fecha = DateTime.Now.AddMinutes(-10)
//                    },
//                    new AlertaMonitoreo
//                    {
//                        Titulo = "Mantenimiento Programado",
//                        Descripcion = "Vehículo #456 requiere mantenimiento preventivo",
//                        Prioridad = "Media",
//                        Fecha = DateTime.Now.AddMinutes(-25)
//                    },
//                    new AlertaMonitoreo
//                    {
//                        Titulo = "Alta Demanda",
//                        Descripcion = "Ruta B presenta alta demanda en horario pico",
//                        Prioridad = "Baja",
//                        Fecha = DateTime.Now.AddMinutes(-45)
//                    }
//                };

//                AlertasActivas = AlertasSistema.Count(a => a.Prioridad == "Alta" || a.Prioridad == "Media");

//                return Page();
//            }
//            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
//            {
//                ModelState.AddModelError(string.Empty, "El servicio API no está disponible. Por favor intente de nuevo");
//                return Page();
//            }
//            catch (Exception)
//            {
//                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar el monitoreo");
//                return Page();
//            }
//        }
//    }

//    public class AlertaMonitoreo
//    {
//        public string Titulo { get; set; } = string.Empty;
//        public string Descripcion { get; set; } = string.Empty;
//        public string Prioridad { get; set; } = string.Empty; // Alta, Media, Baja
//        public DateTime Fecha { get; set; }
//    }
//}
