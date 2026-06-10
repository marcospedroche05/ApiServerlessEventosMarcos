using ApiServerlessEventosMarcos.Data;
using ApiServerlessEventosMarcos.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiServerlessEventosMarcos.Repositories
{
    public class RepositoryEventos
    {
        private EventosContext context;
        private const string S3BaseUrl = "https://bucket-marcos-segundapractica.s3.us-east-1.amazonaws.com/";


        public RepositoryEventos(EventosContext context)
        {
            this.context = context;
        }

        public async Task<List<CategoriaEvento>> GetCategoriasAsync()
        {
            return await this.context.CategoriaEventos.ToListAsync();
        }

        public async Task<List<Evento>> GetEventosAsync()
        {
            var eventos = await this.context.Eventos.ToListAsync();
            eventos.ForEach(e => e.Imagen = S3BaseUrl + e.Imagen);
            return eventos;
        }

        public async Task<List<Evento>> GetEventosCategoriaAsync(int idcategoria)
        {
            var eventos = await this.context.Eventos
                 .Where(x => x.IdCategoria == idcategoria)
                 .ToListAsync();
            eventos.ForEach(e => e.Imagen = S3BaseUrl + e.Imagen);
            return eventos;
        }
    }
}
