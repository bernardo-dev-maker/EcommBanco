namespace EcommerceAPI.Models
{
    public class ProdutoVitrineDto
    {
        public int IdProduto { get; set; }
        public int IdCategoria { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
        public string? UrlImagem { get; set; } 
    }
}
