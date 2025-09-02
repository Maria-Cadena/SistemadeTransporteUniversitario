//using System.Net.Sockets;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

//namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Admin
//{
//    public class UserManagementModel : PageModel
//    {
//        private readonly HttpClient _httpClient;

//        public List<Usuario> Usuarios { get; set; } = new();
//        public int TotalUsuarios { get; set; }
//        public int UsuariosActivos { get; set; }
//        public int TotalConductores { get; set; }
//        public int NuevosUsuariosMes { get; set; }
//        public Dictionary<int, int> ViajesPorUsuario { get; set; } = new();

//        public UserManagementModel(IHttpClientFactory httpClientFactory)
//        {
//            _httpClient = httpClientFactory.CreateClient("API");
//        }

//        public async Task<IActionResult> OnGetAsync()
//        {
//            try
//            {
//                // Obtener usuarios
//                var usuariosResponse = await _httpClient.GetAsync("api/Usuario");
//                if (usuariosResponse.IsSuccessStatusCode)
//                {
//                    Usuarios = await usuariosResponse.Content.ReadFromJsonAsync<List<Usuario>>() ?? new List<Usuario>();

//                    // Calcular estadísticas
//                    TotalUsuarios = Usuarios.Count;
//                    UsuariosActivos = Usuarios.Count(u => u.Estado);
//                    TotalConductores = Usuarios.Count(u => u.TipoUsuario == "Conductor");
//                    NuevosUsuariosMes = Usuarios.Count(u => u.FechaCreacion.Month == DateTime.Now.Month &&
//                                                           u.FechaCreacion.Year == DateTime.Now.Year);
//                }

//                // Obtener estadísticas de viajes por usuario
//                var viajesResponse = await _httpClient.GetAsync("api/Viaje");
//                if (viajesResponse.IsSuccessStatusCode)
//                {
//                    var viajes = await viajesResponse.Content.ReadFromJsonAsync<List<Viaje>>() ?? new List<Viaje>();
//                    ViajesPorUsuario = viajes.GroupBy(v => v.UsuarioId)
//                                           .ToDictionary(g => g.Key, g => g.Count());
//                }

//                return Page();
//            }
//            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
//            {
//                ModelState.AddModelError(string.Empty, "El servicio API no está disponible. Por favor intente de nuevo");
//                return Page();
//            }
//            catch (Exception)
//            {
//                ModelState.AddModelError(string.Empty, "Ocurrió un error al cargar los usuarios");
//                return Page();
//            }
//        }
//    }
//}
