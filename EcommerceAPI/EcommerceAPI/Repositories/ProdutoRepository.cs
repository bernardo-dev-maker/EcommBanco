using System.Data;
using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;



namespace EcommerceAPI.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;

        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        // 1. Busca os produtos executando a Stored Procedure do SQL Server
        public async Task<IEnumerable<object>> ObterVitrineAsync()
        {

            var lista = new List<object>();

            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = "sp_ListarProdutosVitrine";
                command.CommandType = CommandType.StoredProcedure;

                if (command.Connection.State != System.Data.ConnectionState.Open)
                    await command.Connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var item = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            item[reader.GetName(i)] = reader.IsDBNull(i) ? null! : reader.GetValue(i);
                        }
                        lista.Add(item);
                    }
                }
            }

            return lista;
        }

        // 2. Grava um novo produto executando a Stored Procedure do SQL Server
        public async Task SalvarAsync(Produto produto)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_SalvarProdutos @IdCategoria = {0}, @Nome = {1}, @Descricao = {2}, @Preco = {3}, @Estoque = {4}, @UrlImagem = {5}",
                produto.IdCategoria,
                produto.Nome,
                produto.Descricao,
                produto.Preco,
                produto.Estoque,
                produto.UrlImagem
            );
        }
    }
}
