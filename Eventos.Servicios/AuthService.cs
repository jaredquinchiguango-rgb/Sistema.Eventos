
using API.Consumer;
using Eventos.Modelos;
using Eventos.Servicios.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Eventos.Servicios
{
    public class AuthService : Interfaces.IAuthService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;


        public AuthService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> Login(string email, string password)
        {
            var usuarios = Crud<Usuario>.GetAll();

            foreach (var usuario in usuarios)
            {
                if (usuario.usu_email == email)
                {
                    //BCrypt compara el texto plano con el Hash de la base de datos
                    if (BCrypt.Net.BCrypt.Verify(password, usuario.usu_password))
                    {
                        var datosUsuario = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, usuario.usu_nombre),
                        new Claim(ClaimTypes.Email, usuario.usu_email),
                        new Claim(ClaimTypes.NameIdentifier, usuario.usu_id.ToString()),
                    };

                        var credencialDigital = new ClaimsIdentity(datosUsuario, "Cookies");
                        var usuarioAutenticado = new ClaimsPrincipal(credencialDigital);

                        await _httpContextAccessor.HttpContext.SignInAsync("Cookies", usuarioAutenticado);
                        return true;
                    }
                }
            }
            return false;
        }



        public async Task<bool> Register(
            string usu_nombre,
            string usu_apellido,
            string usu_email,
            string usu_password)
        {
            //Verificamos duplicados con endpoints específicos
            var usuarioExistente = Crud<Usuario>.GetAll()
                 .FirstOrDefault(u => u.usu_email == usu_email);

            if (usuarioExistente != null)
            {
                Console.WriteLine("Error: El correo ya está registrado.");
                return false;
            }

            try
            {
                //CREACIÓN DEL OBJETO USUARIO CON HASH SEGURIDAD
                var nuevoUsuario = new Usuario
                {
                    usu_id = 0,
                    usu_nombre = usu_nombre,
                    usu_apellido = usu_apellido,
                    usu_email = usu_email,
                    usu_password = usu_password,
                    RolId = 2
                };
                // Envía el objeto 'nuevoUsuario' (con la clave aún en texto plano) 
                // hacia la API mediante una petición HTTP POST.
                Crud<Usuario>.Create(nuevoUsuario);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar usuario: {ex.Message}");
                return false;
            }
        }
    }
}