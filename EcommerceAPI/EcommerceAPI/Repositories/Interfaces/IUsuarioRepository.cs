using EcommerceAPI.Models; // 1. Dá acesso às classes RegistroClienteDTO e Usuario

namespace EcommerceAPI.Repositories.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<int> CadastrarClienteAsync(RegistroClienteDTO dto);
        Task<Usuarios?> ObterPorEmailAsync(string email);
    }
}
