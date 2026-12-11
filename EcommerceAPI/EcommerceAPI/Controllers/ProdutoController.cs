using EcommerceAPI.Models;
using EcommerceAPI.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoRepository _produtoRepository;

        // O .NET INJETA o IProdutoRepository automaticamente aqui no construtor!
        public ProdutoController(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        // GET: api/Produto/vitrine
        [HttpGet("vitrine")]
        public async Task<IActionResult> ObterVitrine()
        {
            var produtos = await _produtoRepository.ObterVitrineAsync();
            return Ok(produtos);
        }

        // POST: api/Produto
        [HttpPost]
        public async Task<IActionResult> Salvar([FromBody] Produto produto)
        {
            await _produtoRepository.SalvarAsync(produto);
            return Ok(new { mensagem = "Produto cadastrado com sucesso!" });
        }

    }
}
