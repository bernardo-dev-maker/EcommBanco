using System.ComponentModel.DataAnnotations; // Usado para validar campos e chaves de dados

namespace EcommerceAPI.Models
{
    public class Usuarios
    {
        public int IdUsuario { get; set; }
        public string Email { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;
        public string Perfil { get; set; } = string.Empty;
        public bool Ativo { get; set; }
    }
}
