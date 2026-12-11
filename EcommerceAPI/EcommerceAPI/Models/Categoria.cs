namespace EcommerceAPI.Models
{
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Nome { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
    }
}
