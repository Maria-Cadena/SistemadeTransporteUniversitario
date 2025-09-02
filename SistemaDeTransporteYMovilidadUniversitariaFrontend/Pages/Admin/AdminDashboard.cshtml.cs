//using System.Net.Sockets;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

//namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Admin
//{
//    public class AdminDashboardModel : PageModel
//    {
//        private readonly HttpClient _httpClient;

//        public int TotalUsuarios { get; set; }
//        public int NuevosUsuariosHoy { get; set; }
//        public int ViajesCompletados { get; set; }
//        public int ViajesHoy { get; set; }
//        public int VehiculosActivos { get; set; }
//        public int TotalVehiculos { get; set; }
//        public int VehiculosOperativos { get; set; }
//        public int VehiculosMantenimiento { get; set; }
//        public int VehiculosFueraServicio { get; set; }
//        public decimal IngresosMes { get; set; }
//        public decimal PorcentajeCrecimiento { get; set; }
//        public List<ActividadReciente> ActividadReciente { get; set; } = new();
//        // Se ha eliminado la propiedad AlertasSistema
//        public List<string> DiasGrafico { get; set; } = new();
//        public List<int> ViajesGrafico { get; set; } = new();

//        public AdminDashboardModel(IHttpClientFactory httpClientFactory)
//        {
//            _httpClient = httpClientFactory.CreateClient("API");
//        }

//        public async Task<IActionResult> OnGetAsync()
//        {
//            try
//            {
//                // Obtener estadísticas de usuarios
//                var usuariosResponse = await _httpClient.GetAsync("api/Usuario");
//                if (usuariosResponse.IsSuccessStatusCode)
//                {
//                    var usuarios = await usuariosResponse.Content.ReadFromJsonAsync<List<Usuario>>();
//                    TotalUsuarios = usuarios?.Count ?? 0;
//                    NuevosUsuariosHoy = usuarios?.Count(u => u.FechaRegistro.Date == DateTime.Today) ?? 0;
//                }

//                // Obtener estadísticas de viajes
//                var viajesResponse = await _httpClient.GetAsync("api/Viaje");
//                if (viajesResponse.IsSuccessStatusCode)
//                {
//                    var viajes = await viajesResponse.Content.ReadFromJsonAsync<List<Viaje>>();
//                    ViajesCompletados = viajes?.Count(v => v.EstadoViaje == "Completado") ?? 0;
//                    ViajesHoy = viajes?.Count(v => v.FechaViaje.Date == DateTime.Today) ?? 0;

//                    // Datos para el gráfico de viajes por día
//                    var fechasUltimaSemana = Enumerable.Range(0, 7)
//                        .Select(i => DateTime.Today.AddDays(-6 + i))
//                        .ToList();

//                    DiasGrafico = fechasUltimaSemana.Select(f => f.ToString("dd/MM")).ToList();
//                    ViajesGrafico = fechasUltimaSemana.Select(fecha =>
//                        viajes?.Count(v => v.FechaViaje.Date == fecha) ?? 0).ToList();
//                }

//                // Obtener estadísticas de vehículos
//                var vehiculosResponse = await _httpClient.GetAsync("api/Vehiculo");
//                if (vehiculosResponse.IsSuccessStatusCode)
//                {
//                    var vehiculos = await vehiculosResponse.Content.ReadFromJsonAsync<List<Vehiculo>>();
//                    TotalVehiculos = vehiculos?.Count ?? 0;
//                    VehiculosActivos = vehiculos?.Count(v => v.Estado == "Activo") ?? 0;
//                    VehiculosOperativos = vehiculos?.Count(v => v.Estado == "Operativo") ?? 0;
//                    VehiculosMantenimiento = vehiculos?.Count(v => v.Estado == "Mantenimiento") ?? 0;
//                    VehiculosFueraServicio = vehiculos?.Count(v => v.Estado == "Fuera_Servicio") ?? 0;
//                }

//                // Obtener estadísticas financieras
//                var reservasResponse = await _httpClient.GetAsync("api/ReservaViaje");
//                if (reservasResponse.IsSuccessStatusCode)
//                {
//                    var reservas = await reservasResponse.Content.ReadFromJsonAsync<List<ReservaViaje>>();
//                    var reservasMesActual = reservas?.Where(r => r.FechaReserva.Month == DateTime.Now.Month &&
//                                                                 r.FechaReserva.Year == DateTime.Now.Year) ?? new List<ReservaViaje>();
//                    IngresosMes = reservasMesActual.Sum(r => r.MontoTotal);

//                    var reservasMesAnterior = reservas?.Where(r => r.FechaReserva.Month == DateTime.Now.AddMonths(-1).Month &&
//                                                                   r.FechaReserva.Year == DateTime.Now.AddMonths(-1).Year) ?? new List<ReservaViaje>();
//                    var ingresosMesAnterior = reservasMesAnterior.Sum(r => r.MontoTotal);

//                    PorcentajeCrecimiento = ingresosMesAnterior > 0 ?
//                        Math.Round(((IngresosMes - ingresosMesAnterior) / ingresosMesAnterior) * 100, 1) : 0;
//                }

//                // Generar actividad reciente simulada
//                ActividadReciente = new List<ActividadReciente>
//                {
//                    new ActividadReciente { Descripcion = "Nuevo usuario registrado", Fecha = DateTime.Now.AddMinutes(-15), Icono = "user-plus" },
//                    new ActividadReciente { Descripcion = "Viaje completado en Ruta A", Fecha = DateTime.Now.AddMinutes(-30), Icono = "check-circle" },
//                    new ActividadReciente { Descripcion = "Mantenimiento programado para Vehículo #123", Fecha = DateTime.Now.AddHours(-1), Icono = "wrench" },
//                    new ActividadReciente { Descripcion = "Nueva reseña recibida", Fecha = DateTime.Now.AddHours(-2), Icono = "star" },
//                    new ActividadReciente { Descripcion = "Conductor asignado a nueva ruta", Fecha = DateTime.Now.AddHours(-3), Icono = "route" }
//                };

//                // Se ha eliminado la generación de AlertasSistema

//                return Page();
//            }
//            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
//            {
//                ModelState.AddModelError(string.Empty, "El servicio API no está disponible. Por favor intente de nuevo");
//                return Page();
//            }
//            catch (Exception)
//            {
//                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar el dashboard");
//                return Page();
//            }
//        }
//    }

//    public class ActividadReciente
//    {
//        public string Descripcion { get; set; } = string.Empty;
//        public DateTime Fecha { get; set; }
//        public string Icono { get; set; } = string.Empty;
//    }
//}
