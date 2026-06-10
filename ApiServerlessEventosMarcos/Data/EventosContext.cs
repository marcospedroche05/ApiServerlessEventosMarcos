using ApiServerlessEventosMarcos.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiServerlessEventosMarcos.Data
{
    public class EventosContext : DbContext
    {
        public EventosContext(DbContextOptions<EventosContext> options) : base(options) { }

        public DbSet<CategoriaEvento> CategoriaEventos { get; set; }
        public DbSet<Evento> Eventos { get; set; }
    }
}
