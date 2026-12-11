using EcommerceAPI.Models;

namespace EcommerceAPI.Repositories.Interfaces
{
    public interface ICarrinhoRepository
    {
        // Retorna o carrinho do usuário ou 'null' se ele ainda não tiver um
        Task<Carrinho?> ObterPorUsuarioIdAsync(int usuarioId);

        // Adiciona um item ao carrinho usando os dados recebidos no DTO
        Task AdicionarItemAsync(int usuarioId, AdicionarItemDTO dto);

        // Remove um produto específico do carrinho
        Task RemoverItemAsync(int usuarioId, int produtoId);

        // Esvazia o carrinho completamente
        Task LimparCarrinhoAsync(int usuarioId);
    }
}
