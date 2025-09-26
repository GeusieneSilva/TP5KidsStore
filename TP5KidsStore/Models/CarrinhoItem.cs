using TP5KidsStore.Models;

namespace TP5KidsStore.Models
{
    public class CarrinhoItem
    {
        public int ProdutoId { get; set; }
        public Produto Produto { get; set; }
        public int Quantidade { get; set; }

        public decimal Total => Produto.Preco * Quantidade;
    }
}
