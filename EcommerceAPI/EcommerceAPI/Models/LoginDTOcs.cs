using System.ComponentModel.DataAnnotations; // 1. Traz as anotações [Required] e [EmailAddress] para validar o formulário

namespace EcommerceAPI.Models
{
    public class LoginDTOcs
    {

        [Required(ErrorMessage = "O e-mail é obrigatório")]
        [EmailAddress(ErrorMessage = "E-mail em formato inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        public string Senha { get; set; } = string.Empty;
    }
}
