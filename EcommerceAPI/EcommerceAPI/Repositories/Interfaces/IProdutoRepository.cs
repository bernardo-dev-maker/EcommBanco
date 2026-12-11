using EcommerceAPI.Models;

namespace EcommerceAPI.Repositories.Interfaces
{
    public interface IProdutoRepository
    {
        Task<IEnumerable<object>> ObterVitrineAsync();
        Task SalvarAsync(Produto produto);
    }
}
