using System.Reflection.Metadata.Ecma335;
using EcommerceAPI.Models;
using EcommerceAPI.Repositories;
using EcommerceAPI.Repositories.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;


namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase
    {
        // Dependemos exclusivamente da Interface, mantendo as camadas desacopladas
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaController(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        // GET: api/Categoria -> Retorna a lista de categorias
        [HttpGet]
        public async Task<IActionResult> ObterTodas()
        {
            var categorias = await _categoriaRepository.ObterTodasAsync();
            return Ok(categorias);
        }

        // POST: api/Categoria -> Cria uma nova categoria
        [HttpPost]
        public async Task<IActionResult> Salvar([FromBody] Categoria categoria)
        {
            await _categoriaRepository.SalvarAsync(categoria);
            return Ok(new { mensagem = "Categoria cadastrada com sucesso!"});
        }
    }
}
