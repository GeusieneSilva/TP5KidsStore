namespace TP5KidsStore.Models
{
    public class PedidoItem
    {
        public int PedidoItemId { get; set; }

        public int ProdutoId { get; set; }
        public Produto Produto { get; set; } = null!;

        public int Quantidade { get; set; }

        // Subtotal do item
        public decimal Subtotal => Produto.Preco * Quantidade;
    }
}
