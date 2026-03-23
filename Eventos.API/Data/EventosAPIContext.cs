using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Eventos.Modelos;

namespace Eventos.API.Data
{
    public class EventosAPIContext : DbContext
    {
        public EventosAPIContext (DbContextOptions<EventosAPIContext> options)
            : base(options)
        {
        }

        public DbSet<Eventos.Modelos.Categoria_Evento> Categoria_Evento { get; set; } = default!;
        public DbSet<Eventos.Modelos.Evento> Evento { get; set; } = default!;
        public DbSet<Eventos.Modelos.Inscripcion> Inscripcion { get; set; } = default!;
        public DbSet<Eventos.Modelos.Rol> Rol { get; set; } = default!;
        public DbSet<Eventos.Modelos.Ubicacion> Ubicacion { get; set; } = default!;
        public DbSet<Eventos.Modelos.Usuario> Usuario { get; set; } = default!;
    }
}
