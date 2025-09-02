using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Admin
{
    public class DriversModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public DriversModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public int TotalConductores { get; set; }
        public int ConductoresActivos { get; set; }
        public int LicenciasPorVencer { get; set; }
        public int IncidentesRecientes { get; set; }
        public List<ConductorViewModel> Conductores { get; set; } = new();
        public List<AsistenciaHoy> AsistenciaHoy { get; set; } = new();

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

                await LoadDriversData();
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

        private async Task LoadDriversData()
        {
            // Load drivers
            var conductoresResponse = await _httpClient.GetAsync("api/Conductor");
            if (conductoresResponse.IsSuccessStatusCode)
            {
                var conductoresData = await conductoresResponse.Content.ReadFromJsonAsync<List<ConductorDto>>();
                TotalConductores = conductoresData?.Count ?? 0;
                ConductoresActivos = conductoresData?.Count ?? 0; // Mock - assume all active

                Conductores = conductoresData?.Select(c => new ConductorViewModel
                {
                    Id = c.Id,
                    NombreCompleto = "Conductor " + c.Id, // Mock data
                    Iniciales = GetInitials("Conductor " + c.Id),
                    Licencia = c.Licencia,
                    FechaVencimientoLicencia = c.FechaVencimientoLicencia,
                    Empresa = "Empresa Transporte", // Mock data
                    EstaActivo = true,
                    DiasParaVencimiento = c.FechaVencimientoLicencia?.Subtract(DateTime.Now).Days ?? 365
                }).ToList() ?? new List<ConductorViewModel>();
            }

            // Load attendance
            var asistenciaResponse = await _httpClient.GetAsync($"api/RegistroAsistencia/fecha?fecha={DateTime.Today:yyyy-MM-dd}");
            if (asistenciaResponse.IsSuccessStatusCode)
            {
                var asistenciaData = await asistenciaResponse.Content.ReadFromJsonAsync<List<RegistroAsistenciaDto>>();
                AsistenciaHoy = asistenciaData?.Take(5).Select(a => new AsistenciaHoy
                {
                    Nombre = "Usuario " + a.IdUsuario.ToString()[..8],
                    Iniciales = GetInitials("Usuario " + a.IdUsuario.ToString()[..8]),
                    HoraEntrada = a.HoraEntrada,
                    HoraSalida = a.HoraSalida
                }).ToList() ?? new List<AsistenciaHoy>();
            }

            // Mock data
            LicenciasPorVencer = 3;
            IncidentesRecientes = 1;
        }

        private string GetInitials(string name)
        {
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return string.Join("", parts.Take(2).Select(p => p[0])).ToUpper();
        }
    }

    public class ConductorViewModel
    {
        public long Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Iniciales { get; set; }
        public string Licencia { get; set; }
        public DateTime? FechaVencimientoLicencia { get; set; }
        public string Empresa { get; set; }
        public bool EstaActivo { get; set; }
        public int DiasParaVencimiento { get; set; }
    }

    public class AsistenciaHoy
    {
        public string Nombre { get; set; }
        public string Iniciales { get; set; }
        public TimeSpan? HoraEntrada { get; set; }
        public TimeSpan? HoraSalida { get; set; }
    }

    public class RegistroAsistenciaDto
    {
        public long Id { get; set; }
        public Guid IdUsuario { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan? HoraEntrada { get; set; }
        public TimeSpan? HoraSalida { get; set; }
    }
}
