using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAPI.Models
{
    [Table("Carrinho")]
    public class Carrinho
    {
        [Key]//  Adicione essa anotação aqui para definir a Chave Primária
        public int IdCarrinho { get; set; }

        public int IdCliente { get; set; }

        // Relacionamento: Um carrinho possui vários itens
        public List<CarrinhoItem> Itens { get; set; } = new List<CarrinhoItem>();
    }
}
