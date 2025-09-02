using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public DashboardModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        // Dashboard Statistics
        public int TotalVehiculos { get; set; }
        public int VehiculosActivos { get; set; }
        public int RutasActivas { get; set; }
        public int TotalParadas { get; set; }
        public int TotalConductores { get; set; }
        public int ConductoresActivos { get; set; }
        public int ViajesHoy { get; set; }
        public int ViajesCompletados { get; set; }
        public int AlertasActivas { get; set; }

        public List<MantenimientoReciente> MantenimientosRecientes { get; set; } = new();
        public List<AlertaSistema> AlertasRecientes { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                // Check if user is admin
                var userType = HttpContext.Session.GetString("UserType");
                if (userType != "Administrador" && userType != "Personal_Administrativo")
                {
                    return RedirectToPage("/Account/Login");
                }

                await LoadDashboardData();
                return Page();
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ModelState.AddModelError(string.Empty, "El servicio API no está disponible");
                return Page();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar los datos");
                return Page();
            }
        }

        private async Task LoadDashboardData()
        {
            // Load vehicles data
            var vehiculosResponse = await _httpClient.GetAsync("api/Vehiculo");
            if (vehiculosResponse.IsSuccessStatusCode)
            {
                var vehiculos = await vehiculosResponse.Content.ReadFromJsonAsync<List<VehiculoDto>>();
                TotalVehiculos = vehiculos?.Count ?? 0;
                VehiculosActivos = vehiculos?.Count(v => v.Estado == "disponible" || v.Estado == "en_uso") ?? 0;
            }

            // Load routes data
            var rutasResponse = await _httpClient.GetAsync("api/Ruta");
            if (rutasResponse.IsSuccessStatusCode)
            {
                var rutas = await rutasResponse.Content.ReadFromJsonAsync<List<RutaDto>>();
                RutasActivas = rutas?.Count(r => r.EsActiva) ?? 0;
            }

            // Load stops data
            var paradasResponse = await _httpClient.GetAsync("api/Parada");
            if (paradasResponse.IsSuccessStatusCode)
            {
                var paradas = await paradasResponse.Content.ReadFromJsonAsync<List<ParadaDto>>();
                TotalParadas = paradas?.Count ?? 0;
            }

            // Load drivers data
            var conductoresResponse = await _httpClient.GetAsync("api/Conductor");
            if (conductoresResponse.IsSuccessStatusCode)
            {
                var conductores = await conductoresResponse.Content.ReadFromJsonAsync<List<ConductorDto>>();
                TotalConductores = conductores?.Count ?? 0;
                ConductoresActivos = conductores?.Count ?? 0; // Assuming all are active for now
            }

            // Load maintenance data
            var mantenimientoResponse = await _httpClient.GetAsync("api/OrdenMantenimiento");
            if (mantenimientoResponse.IsSuccessStatusCode)
            {
                var mantenimientos = await mantenimientoResponse.Content.ReadFromJsonAsync<List<OrdenMantenimientoDto>>();
                MantenimientosRecientes = mantenimientos?
                    .OrderByDescending(m => m.FechaInicio)
                    .Take(5)
                    .Select(m => new MantenimientoReciente
                    {
                        TipoMantenimiento = "Mantenimiento General",
                        PlacaVehiculo = $"Vehículo {m.IdVehiculo}",
                        FechaInicio = m.FechaInicio,
                        Estado = m.FechaFin.HasValue ? "Completado" : "En Progreso"
                    }).ToList() ?? new List<MantenimientoReciente>();
            }

            // Mock data for trips and alerts
            ViajesHoy = 45;
            ViajesCompletados = 38;
            AlertasActivas = 3;

            AlertasRecientes = new List<AlertaSistema>
            {
                new AlertaSistema { Mensaje = "Vehículo requiere mantenimiento preventivo", Tipo = "advertencia", Timestamp = DateTime.Now.AddHours(-2) },
                new AlertaSistema { Mensaje = "Ruta con retraso promedio de 15 minutos", Tipo = "advertencia", Timestamp = DateTime.Now.AddHours(-4) },
                new AlertaSistema { Mensaje = "Sistema funcionando correctamente", Tipo = "informativa", Timestamp = DateTime.Now.AddHours(-6) }
            };
        }
    }

    public class MantenimientoReciente
    {
        public string TipoMantenimiento { get; set; }
        public string PlacaVehiculo { get; set; }
        public DateTime FechaInicio { get; set; }
        public string Estado { get; set; }
    }

    public class AlertaSistema
    {
        public string Mensaje { get; set; }
        public string Tipo { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class VehiculoDto
    {
        public int Id { get; set; }
        public string Placa { get; set; }
        public string Estado { get; set; }
        public decimal? Kilometraje { get; set; }
        public int? Año { get; set; }
    }

    public class RutaDto
    {
        public int Id { get; set; }
        public string NombreRuta { get; set; }
        public bool EsActiva { get; set; }
        public string Descripcion { get; set; }
    }

    public class ParadaDto
    {
        public int Id { get; set; }
        public string NombreParada { get; set; }
    }

    public class ConductorDto
    {
        public long Id { get; set; }
        public string Licencia { get; set; }
        public DateTime? FechaVencimientoLicencia { get; set; } 

    }

    public class OrdenMantenimientoDto
    {
        public long Id { get; set; }
        public int IdVehiculo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
    }
}
