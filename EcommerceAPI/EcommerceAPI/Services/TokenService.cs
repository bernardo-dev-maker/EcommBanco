using System.Data;
using System.IdentityModel.Tokens.Jwt; // 1. Manipula e cria a estrutura do Token JWT
using System.Security.Claims;          // 2. Guarda as informações codificadas dentro do token (ID, Email, Perfil)
using System.Text;                     // 3. Converte a chave secreta em bytes (Encoding.UTF8)
using EcommerceAPI.Models;             // 4. Dá acesso à classe Usuario
using EcommerceAPI.Services.Interfaces;// 5. Dá acesso à interface ITokenService
using Microsoft.IdentityModel.Tokens;  // 6. Traz as chaves de segurança e algoritmos de assinatura (SymmetricSecurityKey, SecurityAlgorithms)


namespace EcommerceAPI.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GerarToken(Usuarios usuarios)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var chave = Encoding.UTF8.GetBytes(_configuration["Jwt:key"]!);

            // Informações do usuário armazenadas no token (Claims)
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] 
                {
                    new Claim(ClaimTypes.NameIdentifier, usuarios.IdUsuario.ToString()),
                    new Claim(ClaimTypes.Email, usuarios.Email),
                    new Claim(ClaimTypes.Role, usuarios.Perfil)
                }),
                Expires = DateTime.UtcNow.AddHours(8),// Token válido por 8 horas
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(chave),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
