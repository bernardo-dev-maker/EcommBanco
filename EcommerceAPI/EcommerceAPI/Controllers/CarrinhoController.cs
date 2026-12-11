using System.Security.Claims;
using EcommerceAPI.Models;
using EcommerceAPI.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize] //ESSA LINHA EXIGE QUE O USUÁRIO ESTEJA LOGADO COM TOKEN JWT

    public class CarrinhoController : ControllerBase
    {
        private readonly ICarrinhoRepository _carrinhoRepository;

        public CarrinhoController(ICarrinhoRepository carrinhoRepository)
        {
            _carrinhoRepository = carrinhoRepository;
        }

        // Pega o ID do usuário diretamente do Token JWT enviado na requisição
        private int ObterUsuarioId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            // Se a claim existir, converte o ID. Caso contrário, usa o ID 1 como fallback para testes
            if (claim != null && int.TryParse(claim.Value, out int usuarioId))
            {
                return usuarioId;
            }
            return 1;
        }

        [HttpGet]
        public async Task<IActionResult> ObterCarrinho()
        {
            var usuarioId = ObterUsuarioId();
            var carrinho = await _carrinhoRepository.ObterPorUsuarioIdAsync(usuarioId);
            return Ok(carrinho);
        }


        [HttpPost("adicionar")]
        public async Task<IActionResult> AdicionarItem([FromBody] AdicionarItemDTO dto )
        {
            var usuarioId = ObterUsuarioId();
            await _carrinhoRepository.AdicionarItemAsync(usuarioId, dto);
            return Ok(new { mensagem = "Item adicionado ao carrinho com sucesslo!" });
        }

        [HttpDelete("remover/{produtoId}")]
        public async Task<IActionResult> RemoverItem(int produtoId)
        {
            var usuarioId = ObterUsuarioId();
            await _carrinhoRepository.RemoverItemAsync(usuarioId, produtoId);
            return Ok(new { mensagem = "Item removido com sucesso!" });
        }

        [HttpDelete("limpar")]
        public async Task<IActionResult> LimparCarrinho()
        {
            var usuarioId = ObterUsuarioId();
            await _carrinhoRepository.LimparCarrinhoAsync(usuarioId);
            return Ok(new { mensagem = "Carrinho esvaziado com sucesso!" });
        }
    }
}
