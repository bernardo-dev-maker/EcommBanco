using EcommerceAPI.Data; // Dá acesso ao nosso AppDbContext
using EcommerceAPI.Models; // Dá acesso ao modelo Categoria
using EcommerceAPI.Repositories.Interfaces; // Dá acesso à interface ICategoriaRepository
using Microsoft.EntityFrameworkCore; // Dá acesso aos comandos SQL do EF Core


namespace EcommerceAPI.Repositories
{

    // A classe CategoriaRepository assina o contrato da interface ICategoriaRepository
    public class CategoriaRepository : ICategoriaRepository
    {

        // Variável privada que guarda a conexão com o banco de dados
        private readonly AppDbContext _context;

        // Construtor: Recebe o AppDbContext via Injeção de Dependência
        public CategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        // Método 1: Busca todas as categorias executando a Stored Procedure do SQL Server
        public async Task<IEnumerable<Categoria>> ObterTodasAsync()
        {
            // O FromSqlRaw executa o comando "EXEC sp_ListarCategorias" direto no banco
            return await _context.Categorias
                .FromSqlRaw("EXEC sp_ListarCategorias")
                .ToListAsync();
        }

        // Método 2: Salva ou atualiza uma categoria executando a Stored Procedure
        public async Task SalvarAsync(Categoria categoria)
        {
            // O ExecuteSqlRawAsync passa os parâmetros @IdCategoria e @Nome para a Procedure
            await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_SalvarCategoria @Nome = {0}",
                    categoria.Nome
                );
        }
    }
}
