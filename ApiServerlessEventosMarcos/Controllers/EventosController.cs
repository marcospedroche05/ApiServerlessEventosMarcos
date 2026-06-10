using ApiServerlessEventosMarcos.Models;
using ApiServerlessEventosMarcos.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ApiServerlessEventosMarcos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventosController : ControllerBase
    {
        private RepositoryEventos repo;

        public EventosController(RepositoryEventos repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<List<Evento>>> Eventos()
        {
            List<Evento> eventos = await this.repo.GetEventosAsync();
            return Ok(eventos);
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<List<CategoriaEvento>>> Categorias()
        {
            List<CategoriaEvento> categorias = await this.repo.GetCategoriasAsync();
            return Ok(categorias);
        }

        [HttpGet("{idcategoria}")]
        public async Task<ActionResult<List<Evento>>> Eventos(int idcategoria)
        {
            List<Evento> eventos = await this.repo.GetEventosCategoriaAsync(idcategoria);
            return Ok(eventos);
        }
    }
}
