using System.Net.Sockets;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

namespace SistemaDeTransporteYMovilidadUniversitariaFrontend.Pages.Admin
{
    public class RolesPermissionsModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public List<Rol> Roles { get; set; } = new();
        public List<Permiso> Permisos { get; set; } = new();
        public List<RolPermiso> RolPermisos { get; set; } = new();
        public int UsuariosConRoles { get; set; }

        public RolesPermissionsModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                var rolesResponse = await _httpClient.GetAsync("api/Rol");
                var permisosResponse = await _httpClient.GetAsync("api/Permiso");
                var rolPermisosResponse = await _httpClient.GetAsync("api/RolPermiso");
                var usuariosRolesResponse = await _httpClient.GetAsync("api/UsuarioRol");

                if (rolesResponse.IsSuccessStatusCode && permisosResponse.IsSuccessStatusCode)
                {
                    Roles = await rolesResponse.Content.ReadFromJsonAsync<List<Rol>>() ?? new();
                    Permisos = await permisosResponse.Content.ReadFromJsonAsync<List<Permiso>>() ?? new();

                    if (rolPermisosResponse.IsSuccessStatusCode)
                    {
                        RolPermisos = await rolPermisosResponse.Content.ReadFromJsonAsync<List<RolPermiso>>() ?? new();
                    }

                    if (usuariosRolesResponse.IsSuccessStatusCode)
                    {
                        var usuariosRoles = await usuariosRolesResponse.Content.ReadFromJsonAsync<List<UsuarioRol>>() ?? new();
                        // Corregido: Contamos los usuarios únicos de la tabla de relación
                        UsuariosConRoles = usuariosRoles.Select(ur => ur.UsuarioId).Distinct().Count();
                    }

                    return Page();
                }

                if (rolesResponse.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                return StatusCode((int)rolesResponse.StatusCode);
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

    public class Rol
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public int CantidadUsuarios { get; set; }
        public int CantidadPermisos { get; set; }
    }

    public class Permiso
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Modulo { get; set; } = string.Empty;
    }

    public class RolPermiso
    {
        public int RolId { get; set; }
        public int PermisoId { get; set; }
    }

    // Modelo de datos para la tabla de relación Usuario-Rol
    public class UsuarioRol
    {
        public int UsuarioId { get; set; }
        public int RolId { get; set; }
    }
}
