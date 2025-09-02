using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.User
{
    public class ReportProblemModel : PageModel
    {
        private readonly HttpClient _httpClient;

        [BindProperty]
        public ReporteProblema Reporte { get; set; } = new();
        public List<Ruta> Rutas { get; set; } = new();
        public List<ReporteProblema> ReportesRecientes { get; set; } = new();

        public ReportProblemModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
                if (usuarioId == null)
                {
                    return RedirectToPage("/Account/Login");
                }

                var rutasResponse = await _httpClient.GetAsync("api/Ruta");
                var reportesResponse = await _httpClient.GetAsync($"api/Reporte/usuario/{usuarioId}");

                if (rutasResponse.IsSuccessStatusCode)
                {
                    Rutas = await rutasResponse.Content.ReadFromJsonAsync<List<Ruta>>() ?? new();
                }

                if (reportesResponse.IsSuccessStatusCode)
                {
                    var todosReportes = await reportesResponse.Content.ReadFromJsonAsync<List<ReporteProblema>>() ?? new();
                    ReportesRecientes = todosReportes.OrderByDescending(r => r.FechaCreacion).Take(5).ToList();
                }

                // Initialize report with current date
                Reporte.FechaIncidente = DateTime.Now;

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

        public async Task<IActionResult> OnPostCreateReportAsync()
        {
            try
            {
                var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
                if (usuarioId == null)
                {
                    return RedirectToPage("/Account/Login");
                }

                Reporte.UsuarioId = usuarioId.Value;
                Reporte.FechaCreacion = DateTime.Now;
                Reporte.Estado = "Pendiente";

                var response = await _httpClient.PostAsJsonAsync("api/Reporte", Reporte);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Reporte enviado exitosamente. Te contactaremos pronto.";
                    return RedirectToPage();
                }

                ModelState.AddModelError(string.Empty, "Error al enviar el reporte");

                // Reload data for the form
                await OnGetAsync();
                return Page();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al enviar el reporte");
                await OnGetAsync();
                return Page();
            }
        }
    }

    public class ReporteProblema
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public string Prioridad { get; set; } = string.Empty;
        public int? RutaId { get; set; }
        public string PlacaVehiculo { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaIncidente { get; set; }
        public string Ubicacion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
