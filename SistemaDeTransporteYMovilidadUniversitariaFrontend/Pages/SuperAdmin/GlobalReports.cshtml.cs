using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.SuperAdmin
{
    public class GlobalReportsModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public int TotalUsuarios { get; set; }
        public decimal IngresosTotales { get; set; }
        public int ViajesRealizados { get; set; }
        public int ViajesMesActual { get; set; }
        public double PromedioSatisfaccion { get; set; }
        public int TotalReseñas { get; set; }
        public double CrecimientoUsuarios { get; set; }
        public double CrecimientoIngresos { get; set; }

        public List<ReporteUniversidad> ReportesPorUniversidad { get; set; } = new();
        public List<string> MesesLabels { get; set; } = new();
        public List<decimal> IngresosPorMes { get; set; } = new();
        public List<int> DistribucionUsuarios { get; set; } = new();

        public GlobalReportsModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                // Get global statistics
                var statsResponse = await _httpClient.GetAsync("api/Reportes/GlobalStats");
                if (statsResponse.IsSuccessStatusCode)
                {
                    var stats = await statsResponse.Content.ReadFromJsonAsync<GlobalStats>();
                    if (stats != null)
                    {
                        TotalUsuarios = stats.TotalUsuarios;
                        IngresosTotales = stats.IngresosTotales;
                        ViajesRealizados = stats.ViajesRealizados;
                        ViajesMesActual = stats.ViajesMesActual;
                        PromedioSatisfaccion = stats.PromedioSatisfaccion;
                        TotalReseñas = stats.TotalReseñas;
                        CrecimientoUsuarios = stats.CrecimientoUsuarios;
                        CrecimientoIngresos = stats.CrecimientoIngresos;
                    }
                }

                // Get university reports
                var universityResponse = await _httpClient.GetAsync("api/Reportes/UniversityReports");
                if (universityResponse.IsSuccessStatusCode)
                {
                    ReportesPorUniversidad = await universityResponse.Content.ReadFromJsonAsync<List<ReporteUniversidad>>() ?? new();
                }

                // Get chart data
                var chartResponse = await _httpClient.GetAsync("api/Reportes/ChartData");
                if (chartResponse.IsSuccessStatusCode)
                {
                    var chartData = await chartResponse.Content.ReadFromJsonAsync<ChartData>();
                    if (chartData != null)
                    {
                        MesesLabels = chartData.MesesLabels;
                        IngresosPorMes = chartData.IngresosPorMes;
                        DistribucionUsuarios = chartData.DistribucionUsuarios;
                    }
                }

                return Page();
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ModelState.AddModelError(string.Empty, "El servicio API no está disponible. Por favor intente de nuevo");
                return Page();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error");
                return Page();
            }
        }
    }

    public class GlobalStats
    {
        public int TotalUsuarios { get; set; }
        public decimal IngresosTotales { get; set; }
        public int ViajesRealizados { get; set; }
        public int ViajesMesActual { get; set; }
        public double PromedioSatisfaccion { get; set; }
        public int TotalReseñas { get; set; }
        public double CrecimientoUsuarios { get; set; }
        public double CrecimientoIngresos { get; set; }
    }

    public class ReporteUniversidad
    {
        public string NombreUniversidad { get; set; } = string.Empty;
        public string SiglasUniversidad { get; set; } = string.Empty;
        public int UsuariosActivos { get; set; }
        public int ViajesMensuales { get; set; }
        public decimal IngresosMensuales { get; set; }
        public double PromedioSatisfaccion { get; set; }
        public string EstadoSistema { get; set; } = string.Empty;
        public DateTime UltimaActividad { get; set; }
    }

    public class ChartData
    {
        public List<string> MesesLabels { get; set; } = new();
        public List<decimal> IngresosPorMes { get; set; } = new();
        public List<int> DistribucionUsuarios { get; set; } = new();
    }
}
