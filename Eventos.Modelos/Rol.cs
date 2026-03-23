using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Eventos.Modelos
{
    public class Rol
    {
        [Key] public int rol_id { get; set; }

        public string rol_nombre { get; set; }

        List<Usuario>? Usuarios { get; set; } = new List<Usuario>();

    }
}
