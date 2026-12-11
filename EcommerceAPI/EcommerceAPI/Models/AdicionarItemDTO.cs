using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.Models
{
    public class AdicionarItemDTO
    {
        [Required]
        public int IdProduto { get; set; }

        [Range(1, 100, ErrorMessage = "A quantidade deve ser no mínimo 1.")]
        public int Quantidade { get; set; }
    }
}
