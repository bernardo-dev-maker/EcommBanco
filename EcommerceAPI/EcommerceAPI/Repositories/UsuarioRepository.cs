using System.Data;
using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace EcommerceAPI.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> CadastrarClienteAsync(RegistroClienteDTO dto)
        {
            // 1. Gera a Hash segura da senha usando a biblioteca BCrypt
            string senhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha);

            // 2. Prepara e executa a Stored Procedure sp_CadastroCliente
            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = "sp_CadastroCliente";
                command.CommandType = CommandType.StoredProcedure;

                // Adiciona os parâmetros exigidos pela Procedure
                AddParameter(command, "@Email", dto.Email);
                AddParameter(command, "@SenhaHash", senhaHash); // Envia a Hash, NUNCA a senha pura!
                AddParameter(command, "@Nome", dto.Nome);
                AddParameter(command, "@CPF", dto.CPF);
                AddParameter(command, "@Telefone", dto.Telefone);

                // 3. Abre a conexão com o banco se ela estiver fechada
                if (command.Connection.State != ConnectionState.Open)
                    await command.Connection.OpenAsync();

                // 4. Executa a procedure e recebe o NovoIdCliente do SELECT SCOPE_IDENTITY()
                var resultado = await command.ExecuteScalarAsync();

                // 5. Converte o resultado retornado pelo SQL Server para um inteiro e retorna
                return Convert.ToInt32(resultado);
            }

        }

        // NOVO MÉTODO: Adicionado para cumprir o contrato da interface IUsuarioRepository
        public async Task<Usuarios?> ObterPorEmailAsync(string email)
        {
            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = "SELECT IdUsuario, Email, SenhaHash, Perfil, Ativo FROM Usuarios WHERE Email = @Email AND Ativo = 1";
                command.CommandType = CommandType.Text;

                AddParameter(command, "@Email", email);

                if (command.Connection.State != ConnectionState.Open)
                    await command.Connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new Usuarios
                        {
                            IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                            Email = reader["Email"].ToString() ?? string.Empty,
                            SenhaHash = reader["SenhaHash"].ToString() ?? string.Empty,
                            Perfil = reader["Perfil"].ToString() ?? string.Empty,
                            Ativo = Convert.ToBoolean(reader["Ativo"])
                        };
                    }
                }

            }
            return null;
        }

        // MÉTODOS AUXILIARES:
        // Este método precisa ficar dentro da classe para criar cada parâmetro do comando SQL de forma limpa
        private void AddParameter(IDbCommand command, string parameterName, Object value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = parameterName;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
    }
}
