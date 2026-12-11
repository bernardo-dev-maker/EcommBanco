using System.ComponentModel.DataAnnotations;
using System.Security;

namespace EcommerceAPI.Models
{
    public class RegistroClienteDTO
    {
        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail em formato inválido")]
        public string Email { get; set; } = string.Empty;


        [Required(ErrorMessage = "A senha é obrigatório.")]
        [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres.")]
        public string Senha { get; set; } = string.Empty;


        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O CPF é obrigatório.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve ter exatamente 11 dígitos.")]
        public string CPF { get; set; } = string.Empty;

        public string Telefone { get; set; } = string.Empty;

    }
}
