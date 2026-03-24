using System;
using System.Collections.Generic;
using System.Text;

namespace Eventos.Servicios.Interfaces
{
    public interface IAuthService
    {
        Task<bool> Login (string email, string password);
        Task<bool> Register(
            string usu_nombre,
            string usu_apellido,
            string usu_email,
            string usu_password

            );
    }
}
