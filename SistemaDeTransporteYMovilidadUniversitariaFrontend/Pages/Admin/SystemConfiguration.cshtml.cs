using System.Net.Sockets;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Admin
{
    public class SystemConfigurationModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public ConfiguracionSistema Configuracion { get; set; } = new();

        public SystemConfigurationModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/Configuracion");

                if (response.IsSuccessStatusCode)
                {
                    Configuracion = await response.Content.ReadFromJsonAsync<ConfiguracionSistema>() ?? new();
                    return Page();
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    // Initialize with default values if no configuration exists
                    Configuracion = new ConfiguracionSistema
                    {
                        NombreSistema = "Sistema de Transporte Universitario",
                        NombreUniversidad = "Universidad Nacional",
                        CapacidadMaximaVehiculo = 40,
                        TiempoEsperaParadas = 5,
                        RadioGeofencing = 100,
                        VelocidadMaxima = 60,
                        TiempoLimiteReserva = 24,
                        TarifaBase = 2500,
                        DescuentoEstudiantes = 20,
                        DescuentoEmpleados = 15,
                        TiempoSesion = 120,
                        IntentosLoginMaximos = 3
                    };
                    return Page();
                }

                return StatusCode((int)response.StatusCode);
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

    public class ConfiguracionSistema
    {
        public string NombreSistema { get; set; } = string.Empty;
        public string NombreUniversidad { get; set; } = string.Empty;
        public int CapacidadMaximaVehiculo { get; set; }
        public int TiempoEsperaParadas { get; set; }
        public int RadioGeofencing { get; set; }
        public int VelocidadMaxima { get; set; }
        public int TiempoLimiteReserva { get; set; }
        public decimal TarifaBase { get; set; }
        public int DescuentoEstudiantes { get; set; }
        public int DescuentoEmpleados { get; set; }
        public int TiempoSesion { get; set; }
        public int IntentosLoginMaximos { get; set; }
    }
}
