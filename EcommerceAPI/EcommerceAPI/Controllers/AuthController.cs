using EcommerceAPI.Models;
using EcommerceAPI.Repositories.Interfaces;
using EcommerceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ITokenService _tokenService;

        // 1. Atualize o construtor para receber também o ITokenService
        public AuthController(IUsuarioRepository usuarioRepository, ITokenService tokenService)
        {
            _usuarioRepository = usuarioRepository;
            _tokenService = tokenService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistroClienteDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                int idClienteGerado = await _usuarioRepository.CadastrarClienteAsync(dto);

                return Ok(new
                {
                    sucesso = true,
                    mensagem = "Cliente cadastrado com sucesso!",
                    idCliente = idClienteGerado
                });
            }
            catch (Exception ex)

            {
                return BadRequest(new
                {
                    sucesso = false,
                    mensagem = "Erro ao cadastrar cliente.",
                    detalhes = ex.Message
                });
            }
        }

        // 2. Adicione a rota de Login logo abaixo do Registrar
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTOcs dto)
        {
            // Busca o usuário no banco pelo e-mail
            var usuario = await _usuarioRepository.ObterPorEmailAsync(dto.Email);

            if (usuario == null)
                return Unauthorized(new { mensagem = "E-mail ou senha inválida." });

            // Valida a senha usando o BCrypt
            bool senhaValida = BCrypt.Net.BCrypt.Verify(dto.Senha,usuario.SenhaHash);

            if (!senhaValida)
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos" });

            // Gera o Token JWT
            var token = _tokenService.GerarToken(usuario);

            // Retorna o objeto com os dados básicos e o token
            return Ok(new
            {
                usuario = new
                {
                    usuario.IdUsuario,
                    usuario.Email,
                    usuario.Perfil
                },
                token = token
            });

        }
    }
}