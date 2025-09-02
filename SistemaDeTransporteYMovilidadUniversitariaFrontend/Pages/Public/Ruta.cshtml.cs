using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Public
{
    public class RutaModel : PageModel
    {
        private readonly HttpClient _httpClient;



        public List<Ruta> Rutas { get; set; } = new();

        public Dictionary<int, List<RutaParada>> ParadasPorRuta { get; set; } = new();

        public Dictionary<int, List<HorarioRecurrente>> HorariosPorRuta { get; set; } = new();

        public Dictionary<int, List<Tarifa>> TarifasPorRuta { get; set; } = new();



        public RutaModel(IHttpClientFactory httpClientFactory)

        {

            _httpClient = httpClientFactory.CreateClient("API");

        }



        public async Task<IActionResult> OnGetAsync()

        {

            try

            {

                // Obtener todas las rutas activas

                var rutasResponse = await _httpClient.GetAsync("api/Ruta");

                if (rutasResponse.IsSuccessStatusCode)

                {

                    Rutas = await rutasResponse.Content.ReadFromJsonAsync<List<Ruta>>() ?? new List<Ruta>();

                }



                // Obtener paradas por ruta

                var rutaParadaResponse = await _httpClient.GetAsync("api/RutaParada");

                if (rutaParadaResponse.IsSuccessStatusCode)

                {

                    var rutaParadas = await rutaParadaResponse.Content.ReadFromJsonAsync<List<RutaParada>>() ?? new List<RutaParada>();



                    // Obtener información de paradas

                    var paradasResponse = await _httpClient.GetAsync("api/Parada");

                    if (paradasResponse.IsSuccessStatusCode)

                    {

                        var paradas = await paradasResponse.Content.ReadFromJsonAsync<List<Parada>>() ?? new List<Parada>();



                        // Asociar paradas con rutas

                        foreach (var rutaParada in rutaParadas)

                        {

                            var parada = paradas.FirstOrDefault(p => p.Id == rutaParada.IdParada);

                            if (parada != null)

                            {

                                rutaParada.Parada = parada;



                                if (!ParadasPorRuta.ContainsKey(rutaParada.IdRuta))

                                {

                                    ParadasPorRuta[rutaParada.IdRuta] = new List<RutaParada>();

                                }

                                ParadasPorRuta[rutaParada.IdRuta].Add(rutaParada);

                            }

                        }



                        // Ordenar paradas por orden

                        foreach (var key in ParadasPorRuta.Keys.ToList())

                        {

                            ParadasPorRuta[key] = ParadasPorRuta[key].OrderBy(p => p.Orden).ToList();

                        }

                    }

                }



                // Obtener horarios (simulados ya que no hay endpoint específico en los controladores)

                foreach (var ruta in Rutas)

                {

                    HorariosPorRuta[ruta.Id] = GenerarHorariosSimulados(ruta.Id);

                }



                // Obtener tarifas

                var tarifasResponse = await _httpClient.GetAsync("api/Tarifa");

                if (tarifasResponse.IsSuccessStatusCode)

                {

                    var tarifas = await tarifasResponse.Content.ReadFromJsonAsync<List<Tarifa>>() ?? new List<Tarifa>();



                    foreach (var ruta in Rutas)

                    {

                        // Asociar tarifas por zona tarifaria

                        var tarifasRuta = tarifas.Where(t => t.IdZona == ruta.IdZonaTarifa).ToList();

                        if (tarifasRuta.Any())

                        {

                            TarifasPorRuta[ruta.Id] = tarifasRuta;

                        }

                        else

                        {

                            // Tarifa por defecto si no hay zona específica

                            TarifasPorRuta[ruta.Id] = tarifas.Take(1).ToList();

                        }

                    }

                }



                return Page();

            }

            catch (HttpRequestException ex) when (ex.InnerException is SocketException)

            {

                ModelState.AddModelError(string.Empty, "El servicio API no está disponible. Por favor intente de nuevo.");

                return Page();

            }

            catch (Exception)

            {

                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar la información de rutas.");

                return Page();

            }

        }



        private List<HorarioRecurrente> GenerarHorariosSimulados(int rutaId)

        {

            // Simulación de horarios ya que no hay endpoint específico

            var horarios = new List<HorarioRecurrente>();

            var horasBase = new[] { "06:00", "07:30", "09:00", "10:30", "12:00", "13:30", "15:00", "16:30", "18:00", "19:30" };



            foreach (var hora in horasBase)

            {

                if (TimeSpan.TryParse(hora, out var timeSpan))

                {

                    horarios.Add(new HorarioRecurrente

                    {

                        Id = horarios.Count + 1,

                        IdRuta = rutaId,

                        HoraSalida = timeSpan,

                        DiasSemana = "Lunes,Martes,Miércoles,Jueves,Viernes"

                    });

                }

            }



            return horarios;

        }
    }
}
