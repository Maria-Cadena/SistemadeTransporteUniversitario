using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Admin
{
    public class ReportsModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public ReportsModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public int ViajesCompletados { get; set; }
        public decimal ConsumoTotal { get; set; }
        public int PasajerosTransportados { get; set; }
        public int TotalIncidentes { get; set; }
        public List<ReporteReciente> ReportesRecientes { get; set; } = new();
        public List<ConsumoVehiculo> ConsumoVehiculos { get; set; } = new();
        public List<AccidenteReciente> AccidentesRecientes { get; set; } = new();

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

                await LoadReportsData();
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

        private async Task LoadReportsData()
        {
            // Load fuel consumption data
            var combustibleResponse = await _httpClient.GetAsync("api/HistorialConsumoCombustible");
            if (combustibleResponse.IsSuccessStatusCode)
            {
                var combustibleData = await combustibleResponse.Content.ReadFromJsonAsync<List<HistorialConsumoCombustibleDto>>();
                ConsumoTotal = combustibleData?.Sum(c => c.CantidadLitros) ?? 0;

                ConsumoVehiculos = combustibleData?
                    .GroupBy(c => c.IdVehiculo)
                    .Take(10)
                    .Select(g => new ConsumoVehiculo
                    {
                        PlacaVehiculo = $"VEH-{g.Key:000}",
                        TotalLitros = g.Sum(c => c.CantidadLitros),
                        CostoTotal = g.Sum(c => c.CostoTotal),
                        Eficiencia = Math.Round((decimal)(g.Sum(c => (double)(c.KilometrajeRegistrado ?? 0)) / g.Sum(c => (double)c.CantidadLitros)), 1)
                    }).ToList() ?? new List<ConsumoVehiculo>();
            }

            // Load accidents data
            var accidentesResponse = await _httpClient.GetAsync("api/RegistroAccidente");
            if (accidentesResponse.IsSuccessStatusCode)
            {
                var accidentesData = await accidentesResponse.Content.ReadFromJsonAsync<List<RegistroAccidenteDto>>();
                TotalIncidentes = accidentesData?.Count ?? 0;

                AccidentesRecientes = accidentesData?
                    .OrderByDescending(a => a.FechaAccidente)
                    .Take(10)
                    .Select(a => new AccidenteReciente
                    {
                        FechaAccidente = a.FechaAccidente,
                        PlacaVehiculo = $"VEH-{a.IdVehiculo:000}",
                        NombreConductor = a.IdConductor.HasValue ? $"Conductor {a.IdConductor}" : "N/A",
                        Severidad = GetRandomSeverity()
                    }).ToList() ?? new List<AccidenteReciente>();
            }

            // Mock data
            ViajesCompletados = 1247;
            PasajerosTransportados = 15680;

            ReportesRecientes = new List<ReporteReciente>
            {
                new ReporteReciente { Nombre = "Consumo Mensual", Descripcion = "Reporte de combustible", FechaGeneracion = DateTime.Now.AddDays(-1) },
                new ReporteReciente { Nombre = "Mantenimientos", Descripcion = "Órdenes completadas", FechaGeneracion = DateTime.Now.AddDays(-3) },
                new ReporteReciente { Nombre = "Asistencia Personal", Descripcion = "Control de horarios", FechaGeneracion = DateTime.Now.AddDays(-5) }
            };
        }

        private string GetRandomSeverity()
        {
            var severities = new[] { "Baja", "Media", "Alta" };
            return severities[new Random().Next(severities.Length)];
        }
    }

    public class ReporteReciente
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaGeneracion { get; set; }
    }

    public class ConsumoVehiculo
    {
        public string PlacaVehiculo { get; set; }
        public decimal TotalLitros { get; set; }
        public decimal CostoTotal { get; set; }
        public decimal Eficiencia { get; set; }
    }

    public class AccidenteReciente
    {
        public DateTime FechaAccidente { get; set; }
        public string PlacaVehiculo { get; set; }
        public string NombreConductor { get; set; }
        public string Severidad { get; set; }
    }

    public class HistorialConsumoCombustibleDto
    {
        public long Id { get; set; }
        public int IdVehiculo { get; set; }
        public DateTime Fecha { get; set; }
        public decimal CantidadLitros { get; set; }
        public decimal CostoTotal { get; set; }
        public decimal? KilometrajeRegistrado { get; set; }
    }

    public class RegistroAccidenteDto
    {
        public long Id { get; set; }
        public int IdVehiculo { get; set; }
        public long? IdConductor { get; set; }
        public DateTime FechaAccidente { get; set; }
        public string Descripcion { get; set; }
    }
}
