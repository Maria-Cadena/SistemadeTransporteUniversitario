using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.User
{
    public class AccountSettingsModel : PageModel
    {
        private readonly HttpClient _httpClient;

        [BindProperty]
        public Usuario Usuario { get; set; } = new();

        [BindProperty]
        public string Telefono { get; set; } = string.Empty;

        public List<Parada> Paradas { get; set; } = new();
        public List<Ruta> Rutas { get; set; } = new();

        public AccountSettingsModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                var usuarioIdString = HttpContext.Session.GetString("UsuarioId");
                if (string.IsNullOrEmpty(usuarioIdString))
                {
                    return RedirectToPage("/Account/Login");
                }
                var usuarioId = Guid.Parse(usuarioIdString);

                var usuarioResponse = await _httpClient.GetAsync($"api/Usuario/{usuarioId}");
                var paradasResponse = await _httpClient.GetAsync("api/Parada");
                var rutasResponse = await _httpClient.GetAsync("api/Ruta");

                if (usuarioResponse.IsSuccessStatusCode)
                {
                    Usuario = await usuarioResponse.Content.ReadFromJsonAsync<Usuario>() ?? new();

                    // Lógica para obtener el teléfono
                    if (Usuario.IdPersona.HasValue)
                    {
                        // Asumiendo un endpoint para obtener el contacto por IdPersona y TipoContacto.
                        // El TipoContacto para teléfono debe ser el ID correcto (ej: 1).
                        // Esto podría ser un endpoint GET /api/ContactoPersona/ByPersonaAndType/{idPersona}/{idTipoContacto}
                        var contactoResponse = await _httpClient.GetAsync($"api/ContactoPersona/ByPersona/{Usuario.IdPersona}");
                        if (contactoResponse.IsSuccessStatusCode)
                        {
                            var contactos = await contactoResponse.Content.ReadFromJsonAsync<List<ContactoPersona>>();
                            var telefonoContacto = contactos?.FirstOrDefault(c => c.Contacto?.Nombre == "Teléfono");
                            if (telefonoContacto != null)
                            {
                                Telefono = telefonoContacto.Valor;
                            }
                        }
                    }
                }

                if (paradasResponse.IsSuccessStatusCode)
                {
                    Paradas = await paradasResponse.Content.ReadFromJsonAsync<List<Parada>>() ?? new();
                }

                if (rutasResponse.IsSuccessStatusCode)
                {
                    Rutas = await rutasResponse.Content.ReadFromJsonAsync<List<Ruta>>() ?? new();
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

        public async Task<IActionResult> OnPostUpdateAccountAsync()
        {
            try
            {
                var usuarioIdString = HttpContext.Session.GetString("UsuarioId");
                if (string.IsNullOrEmpty(usuarioIdString))
                {
                    return RedirectToPage("/Account/Login");
                }
                var usuarioId = Guid.Parse(usuarioIdString);

                // Asumimos que la API del usuario se actualiza de forma normal
                var response = await _httpClient.PutAsJsonAsync($"api/Usuario/{usuarioId}", Usuario);
                if (response.IsSuccessStatusCode)
                {
                    // Lógica para actualizar el teléfono
                    if (Usuario.IdPersona.HasValue && !string.IsNullOrEmpty(Telefono))
                    {
                        var contactoResponse = await _httpClient.GetAsync($"api/ContactoPersona/ByPersona/{Usuario.IdPersona}");
                        if (contactoResponse.IsSuccessStatusCode)
                        {
                            var contactos = await contactoResponse.Content.ReadFromJsonAsync<List<ContactoPersona>>();
                            var telefonoContacto = contactos?.FirstOrDefault(c => c.Contacto?.Nombre == "Teléfono");

                            if (telefonoContacto != null)
                            {
                                telefonoContacto.Valor = Telefono;
                                await _httpClient.PutAsJsonAsync($"api/ContactoPersona/{telefonoContacto.Id}", telefonoContacto);
                            }
                            else
                            {
                                // Si el teléfono no existe, crea un nuevo contacto
                                var nuevoContacto = new ContactoPersona
                                {
                                    IdPersona = Usuario.IdPersona.Value,
                                    // Asumiendo que el ID para teléfono es 1, o se puede obtener del API
                                    IdTipoContacto = 1,
                                    Valor = Telefono
                                };
                                await _httpClient.PostAsJsonAsync("api/ContactoPersona", nuevoContacto);
                            }
                        }
                    }
                    TempData["SuccessMessage"] = "Información de cuenta actualizada exitosamente";
                    return RedirectToPage();
                }
                ModelState.AddModelError(string.Empty, "Error al actualizar la información");
                return Page();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar");
                return Page();
            }
        }
    }
}
