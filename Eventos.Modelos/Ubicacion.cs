using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Eventos.Modelos
{
    public class Ubicacion
    {
        [Key] public int ubi_id { get; set; }

        public string ubi_nombre_lugar { get; set; }

        public string ubi_direccion { get; set; }

        List<Evento>? eventos { get; set; } = new List<Evento>();
    }
}
