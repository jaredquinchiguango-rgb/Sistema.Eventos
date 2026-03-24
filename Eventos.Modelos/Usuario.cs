using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Eventos.Modelos
{
    public class Usuario
    {
        [Key] public int usu_id { get; set; }

        public string usu_nombre { get; set; }
        public string usu_apellido { get; set; }
        public string usu_email { get; set; }

        public string usu_password { get; set; }

        [ForeignKey("RolId")]

        public int RolId { get; set; }
        public Rol? Rol { get; set; }

        List<Inscripcion>? inscripciones { get; set; } = new List<Inscripcion>();
         List<Evento>? eventos { get; set; } = new List<Evento>();

    }
}
