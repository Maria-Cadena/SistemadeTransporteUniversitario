using System.Net.Sockets;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Admin
{
    public class FinancialMonitoringModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public decimal TotalIngresos { get; set; }
        public decimal TotalGastos { get; set; }
        public List<CategoriaFinanciera> IngresosPorCategoria { get; set; } = new();
        public List<CategoriaFinanciera> GastosPorCategoria { get; set; } = new();

        public FinancialMonitoringModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                var ingresosResponse = await _httpClient.GetAsync("api/Finanzas/ingresos");
                var gastosResponse = await _httpClient.GetAsync("api/Finanzas/gastos");

                if (ingresosResponse.IsSuccessStatusCode && gastosResponse.IsSuccessStatusCode)
                {
                    var ingresos = await ingresosResponse.Content.ReadFromJsonAsync<List<RegistroFinanciero>>();
                    var gastos = await gastosResponse.Content.ReadFromJsonAsync<List<RegistroFinanciero>>();

                    TotalIngresos = ingresos?.Sum(i => i.Monto) ?? 0;
                    TotalGastos = gastos?.Sum(g => g.Monto) ?? 0;

                    // Group by category
                    IngresosPorCategoria = ingresos?.GroupBy(i => i.Categoria)
                        .Select(g => new CategoriaFinanciera
                        {
                            Categoria = g.Key,
                            Monto = g.Sum(x => x.Monto),
                            Porcentaje = TotalIngresos > 0 ? (g.Sum(x => x.Monto) / TotalIngresos * 100) : 0
                        }).ToList() ?? new();

                    GastosPorCategoria = gastos?.GroupBy(g => g.Categoria)
                        .Select(g => new CategoriaFinanciera
                        {
                            Categoria = g.Key,
                            Monto = g.Sum(x => x.Monto),
                            Porcentaje = TotalGastos > 0 ? (g.Sum(x => x.Monto) / TotalGastos * 100) : 0
                        }).ToList() ?? new();

                    return Page();
                }

                if (ingresosResponse.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                return StatusCode((int)ingresosResponse.StatusCode);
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

    public class RegistroFinanciero
    {
        public int Id { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    public class CategoriaFinanciera
    {
        public string Categoria { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public decimal Porcentaje { get; set; }
    }
}
