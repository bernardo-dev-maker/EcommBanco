using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices.JavaScript;


namespace EcommerceAPI.Models
{
    [Table("CarrinhoItem")]
    public class CarrinhoItem
    {
        [Key]
        public int IdCarrinhoItem { get; set; }
        public int IdCarrinho { get; set; }
        public int IdProduto { get; set; }
        public int Quantidade { get; set; }

        // [Column(TypeName = "decimal(18,2)")]
        //public decimal PrecoUnitario { get; set; }

        [JsonIgnore]
        [ForeignKey("IdCarrinho")]
        public Carrinho? Carrinho { get; set; }


        // Propriedade de navegação para facilitar a leitura dos dados do produto
        [ForeignKey("IdProduto")]
        public Produto? Produto { get; set; }
    }
}
