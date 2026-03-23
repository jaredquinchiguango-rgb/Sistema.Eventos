using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Eventos.Modelos
{
    public class Evento
    {
        [Key] public int eve_id { get; set; }
        public string eve_titulo { get; set; }
        public string eve_descripcion { get; set; }
        public DateTime eve_fecha_hora { get; set; }

        public int eve_cupo_max { get; set; }

        public bool eve_estado { get; set; }

        [ForeignKey("UsuarioId")]
        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        [ForeignKey("Categoria_EventoId")]

        public int Categoria_EventoId { get; set; }
        public Categoria_Evento? Categoria_Evento { get; set; }

        [ForeignKey("UbicacionId")]
        public int UbicacionId { get; set; }

        public Ubicacion? Ubicacion { get; set; }

        List<Inscripcion>? inscripciones { get; set; } = new List<Inscripcion>();

    }
}
