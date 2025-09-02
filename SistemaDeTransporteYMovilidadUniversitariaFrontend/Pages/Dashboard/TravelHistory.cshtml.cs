using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Dashboard
{
    public class TravelHistoryModel : PageModel
    {
        private readonly HttpClient _httpClient;

        [BindProperty(SupportsGet = true)]
        [DataType(DataType.Date)]
        public DateTime? FechaInicio { get; set; }

        [BindProperty(SupportsGet = true)]
        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? EstadoFiltro { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PaginaActual { get; set; } = 1;

        public List<ViajeHistorial> Viajes { get; set; } = new();
        public int TotalViajes { get; set; }
        public int TotalPaginas { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;

        public TravelHistoryModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                // Obtener ID del usuario de la sesión (esto debería venir de la autenticación)
                var userId = "user-guid-here"; // Reemplazar con el ID real del usuario autenticado

                var queryParams = new List<string>
                {
                    $"pagina={PaginaActual}",
                    $"tamano=10"
                };

                if (FechaInicio.HasValue)
                    queryParams.Add($"fechaInicio={FechaInicio.Value:yyyy-MM-dd}");

                if (FechaFin.HasValue)
                    queryParams.Add($"fechaFin={FechaFin.Value:yyyy-MM-dd}");

                if (!string.IsNullOrEmpty(EstadoFiltro))
                    queryParams.Add($"estado={EstadoFiltro}");

                var queryString = string.Join("&", queryParams);
                var response = await _httpClient.GetAsync($"api/Reserva/usuario/{userId}?{queryString}");

                if (response.IsSuccessStatusCode)
                {
                    var reservas = await response.Content.ReadFromJsonAsync<List<dynamic>>();

                    // Mapear las reservas a objetos de historial de viajes
                    Viajes = MapearReservasAHistorial(reservas);
                    TotalViajes = Viajes.Count;
                    TotalPaginas = (int)Math.Ceiling(TotalViajes / 10.0);

                    return Page();
                }
                else if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    Viajes = new List<ViajeHistorial>();
                    return Page();
                }

                ErrorMessage = "Error al cargar el historial de viajes.";
                return Page();
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ErrorMessage = "El servicio no está disponible. Por favor intenta de nuevo.";
                return Page();
            }
            catch (Exception)
            {
                ErrorMessage = "Ocurrió un error inesperado.";
                return Page();
            }
        }

        private List<ViajeHistorial> MapearReservasAHistorial(List<dynamic>? reservas)
        {
            if (reservas == null) return new List<ViajeHistorial>();

            // Datos de ejemplo mientras se implementa la API completa
            return new List<ViajeHistorial>
            {
                new ViajeHistorial
                {
                    Id = Guid.NewGuid(),
                    NombreRuta = "Ruta Campus Norte",
                    FechaViaje = DateTime.Now.AddDays(-5),
                    HoraSalida = TimeSpan.FromHours(8.5),
                    Costo = 2.50m,
                    Estado = "completado",
                    ParadaOrigen = "Terminal Central",
                    ParadaDestino = "Campus Norte",
                    TieneCalificacion = false
                },
                new ViajeHistorial
                {
                    Id = Guid.NewGuid(),
                    NombreRuta = "Ruta Centro Ciudad",
                    FechaViaje = DateTime.Now.AddDays(-10),
                    HoraSalida = TimeSpan.FromHours(14.25),
                    Costo = 3.00m,
                    Estado = "completado",
                    ParadaOrigen = "Campus Sur",
                    ParadaDestino = "Centro Comercial",
                    TieneCalificacion = true
                },
                new ViajeHistorial
                {
                    Id = Guid.NewGuid(),
                    NombreRuta = "Ruta Residencias",
                    FechaViaje = DateTime.Now.AddDays(-3),
                    HoraSalida = TimeSpan.FromHours(18.0),
                    Costo = 2.00m,
                    Estado = "cancelado",
                    ParadaOrigen = "Campus Principal",
                    ParadaDestino = "Residencias Estudiantiles",
                    TieneCalificacion = false
                }
            };
        }
    }

    public class ViajeHistorial
    {
        public Guid Id { get; set; }
        public string NombreRuta { get; set; } = string.Empty;
        public DateTime FechaViaje { get; set; }
        public TimeSpan HoraSalida { get; set; }
        public decimal Costo { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string ParadaOrigen { get; set; } = string.Empty;
        public string ParadaDestino { get; set; } = string.Empty;
        public bool TieneCalificacion { get; set; }
    }
}
