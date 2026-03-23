using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Eventos.Modelos
{
    public class Categoria_Evento
    {
        [Key] public int cat_eve_id { get; set; }

        public string cat_eve_nombre { get; set; }

        List<Evento>? eventos { get; set; } = new List<Evento>();
    }
}
