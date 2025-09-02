using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Admin
{
    public class FleetModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public FleetModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public int TotalVehiculos { get; set; }
        public int VehiculosDisponibles { get; set; }
        public int VehiculosEnUso { get; set; }
        public int VehiculosMantenimiento { get; set; }
        public int ProximosServicios { get; set; }
        public List<VehiculoViewModel> Vehiculos { get; set; } = new();
        public List<MantenimientoProximo> ProximosMantenimientos { get; set; } = new();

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

                await LoadFleetData();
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

        private async Task LoadFleetData()
        {
            // Load vehicles
            var vehiculosResponse = await _httpClient.GetAsync("api/Vehiculo");
            if (vehiculosResponse.IsSuccessStatusCode)
            {
                var vehiculosData = await vehiculosResponse.Content.ReadFromJsonAsync<List<VehiculoDto>>();
                TotalVehiculos = vehiculosData?.Count ?? 0;
                VehiculosDisponibles = vehiculosData?.Count(v => v.Estado == "disponible") ?? 0;
                VehiculosEnUso = vehiculosData?.Count(v => v.Estado == "en_uso") ?? 0;
                VehiculosMantenimiento = vehiculosData?.Count(v => v.Estado == "mantenimiento") ?? 0;

                Vehiculos = vehiculosData?.Select(v => new VehiculoViewModel
                {
                    Id = v.Id,
                    Placa = v.Placa,
                    Estado = v.Estado,
                    Kilometraje = v.Kilometraje,
                    Año = v.Año ?? DateTime.Now.Year,
                    Modelo = "Modelo Genérico", // Mock data
                    Capacidad = 45, // Mock data
                    UltimoServicio = DateTime.Now.AddDays(-30) // Mock data
                }).ToList() ?? new List<VehiculoViewModel>();
            }

            // Mock data for maintenance
            ProximosServicios = 5;
            ProximosMantenimientos = new List<MantenimientoProximo>
            {
                new MantenimientoProximo { PlacaVehiculo = "ABC-123", TipoMantenimiento = "Mantenimiento Preventivo", FechaProgramada = DateTime.Now.AddDays(3), EsUrgente = false },
                new MantenimientoProximo { PlacaVehiculo = "DEF-456", TipoMantenimiento = "Cambio de Aceite", FechaProgramada = DateTime.Now.AddDays(1), EsUrgente = true },
                new MantenimientoProximo { PlacaVehiculo = "GHI-789", TipoMantenimiento = "Revisión de Frenos", FechaProgramada = DateTime.Now.AddDays(7), EsUrgente = false }
            };
        }
    }

    public class VehiculoViewModel
    {
        public int Id { get; set; }
        public string Placa { get; set; }
        public string Estado { get; set; }
        public decimal? Kilometraje { get; set; }
        public int Año { get; set; }
        public string Modelo { get; set; }
        public int Capacidad { get; set; }
        public DateTime? UltimoServicio { get; set; }
    }

    public class MantenimientoProximo
    {
        public string PlacaVehiculo { get; set; }
        public string TipoMantenimiento { get; set; }
        public DateTime FechaProgramada { get; set; }
        public bool EsUrgente { get; set; }
    }
}
