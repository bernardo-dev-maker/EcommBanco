using System.Text.Json.Serialization;

namespace EcommerceAPI.Models
{
    public class Produto
    {
        public int IdProduto { get; set; }
        public int IdCategoria { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
        public string UrlImagem { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
        public DateTime DataCadastro { get; set; } = DateTime.Now;


        [JsonIgnore] ///esconde esta propriedade na documentação do Swagger


        //PROPRIEDADE DE NAVEGAVEÇÃO (RELACIONAMENTO)
        public Categoria? Categoria { get; set; }

    }
}
