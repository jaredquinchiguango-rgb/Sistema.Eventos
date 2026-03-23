using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Eventos.Modelos
{
    public class Inscripcion
    {
        [Key] public int ins_id { get; set; }

        public DateTime ins_fecha { get; set; }

        [ForeignKey("UsuarioId")]
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        [ForeignKey("EventoId")]
        public int EventoId { get; set; }
        public Evento? Evento { get; set; }
    }
}
