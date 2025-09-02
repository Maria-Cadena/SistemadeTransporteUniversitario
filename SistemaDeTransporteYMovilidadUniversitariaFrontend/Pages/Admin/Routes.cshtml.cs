using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Admin
{
    public class RoutesModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public RoutesModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public int TotalRutas { get; set; }
        public int TotalParadas { get; set; }
        public int HorariosActivos { get; set; }
        public int RestriccionesActivas { get; set; }
        public List<RutaViewModel> Rutas { get; set; } = new();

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

                await LoadRoutesData();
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

        private async Task LoadRoutesData()
        {
            // Load routes
            var rutasResponse = await _httpClient.GetAsync("api/Ruta");
            if (rutasResponse.IsSuccessStatusCode)
            {
                var rutasData = await rutasResponse.Content.ReadFromJsonAsync<List<RutaDto>>();
                TotalRutas = rutasData?.Count ?? 0;

                Rutas = rutasData?.Select(r => new RutaViewModel
                {
                    Id = r.Id,
                    NombreRuta = r.NombreRuta,
                    Descripcion = r.Descripcion ?? "Sin descripción",
                    EsActiva = r.EsActiva,
                    TotalParadas = 5, // Mock data
                    TotalHorarios = 8  // Mock data
                }).ToList() ?? new List<RutaViewModel>();
            }

            // Load stops
            var paradasResponse = await _httpClient.GetAsync("api/Parada");
            if (paradasResponse.IsSuccessStatusCode)
            {
                var paradas = await paradasResponse.Content.ReadFromJsonAsync<List<ParadaDto>>();
                TotalParadas = paradas?.Count ?? 0;
            }

            // Load restrictions
            var restriccionesResponse = await _httpClient.GetAsync("api/RestriccionRuta");
            if (restriccionesResponse.IsSuccessStatusCode)
            {
                var restricciones = await restriccionesResponse.Content.ReadFromJsonAsync<List<RestriccionRutaDto>>();
                RestriccionesActivas = restricciones?.Count ?? 0;
            }

            // Mock data for schedules
            HorariosActivos = 24;
        }
    }

    public class RutaViewModel
    {
        public int Id { get; set; }
        public string NombreRuta { get; set; }
        public string Descripcion { get; set; }
        public bool EsActiva { get; set; }
        public int TotalParadas { get; set; }
        public int TotalHorarios { get; set; }
    }

    public class RestriccionRutaDto
    {
        public long Id { get; set; }
        public int IdRuta { get; set; }
        public string TipoRestriccion { get; set; }
        public string Descripcion { get; set; }
    }
}
