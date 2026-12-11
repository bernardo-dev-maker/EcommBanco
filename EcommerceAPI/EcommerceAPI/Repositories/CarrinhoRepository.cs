using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace EcommerceAPI.Repositories
{
    public class CarrinhoRepository : ICarrinhoRepository
    {
        private readonly AppDbContext _context;

        // O Entity Framework injeta o contexto do banco de dados aqui
        // 1. CONSTRUTOR: Recebe o banco de dados
        public CarrinhoRepository(AppDbContext context)
        {
            _context = context;
        }




        // 2. MÉTODO 1: Busca o carrinho do usuário pelo ID
        public async Task<Carrinho?> ObterPorUsuarioIdAsync(int usuarioId)
        {
            return await _context.Carrinhos
                .Include(c => c.Itens)
                .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(c => c.IdCliente == usuarioId);
        }



        // 3. MÉTODO 2: Adiciona ou atualiza um item dentro do carrinho
        public async Task AdicionarItemAsync(int usuarioId, AdicionarItemDTO dto)
        {
            // Busca o carrinho existente do usuário
            var carrinho = await ObterPorUsuarioIdAsync(usuarioId);

            // Se não existir carrinho para esse usuário, cria um novo
            if (carrinho ==null)
            {
                carrinho = new Carrinho { IdCliente = usuarioId };
                _context.Carrinhos.Add(carrinho);
                await _context.SaveChangesAsync();
            }

            // Procura se o item já está na lista do carrinho
            var itemExistente = carrinho.Itens.FirstOrDefault(i => i.IdProduto == dto.IdProduto);

            if (itemExistente != null)
            {
                // Se o produto já estava no carrinho, só aumenta a quantidade
                itemExistente.Quantidade += dto.Quantidade;
            }
            else
            {
                // Se é um produto novo no carrinho, adiciona à lista
                carrinho.Itens.Add(new CarrinhoItem
                {
                    IdProduto = dto.IdProduto,
                    Quantidade = dto.Quantidade
                });
            }

            // Salva as alterações no banco de dados
            await _context.SaveChangesAsync();
        }



        //4. Método RemoverItemAsync

        public async Task RemoverItemAsync(int usuarioId, int produtoId)
        {
            // Busca o carrinho do usuário
            var carrinho = await ObterPorUsuarioIdAsync(usuarioId);
            if (carrinho == null)
                return;

            // Encontra o item específico que queremos remover
            var item = carrinho.Itens.FirstOrDefault(i => i.IdProduto == produtoId);
            if (item != null)
            {
                carrinho.Itens.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        // 5 Método LimparCarrinhoAsync

        public async Task LimparCarrinhoAsync(int usuarioId)
        {
            // Busca o carrinho do usuário
            var carrinho = await ObterPorUsuarioIdAsync(usuarioId);
            if (carrinho == null)
                return;

            // Esvazia a lista de itens
            carrinho.Itens.Clear();
            await _context.SaveChangesAsync();
        }
    }
}

