using TP5KidsStore.Data;
using TP5KidsStore.Models;

namespace TP5KidsStore.Services
{
    public class PedidoService
    {
        private readonly AppDbContext _context;

        public PedidoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Pedido> CriarPedidoAsync(int usuarioId, List<CarrinhoItem> itens, EnderecoDeEntrega endereco)
        {
            var pedido = new Pedido
            {
                UsuarioId = usuarioId,
                Itens = itens.Select(i => new PedidoItem
                {
                    ProdutoId = i.ProdutoId,
                    Produto = i.Produto,
                    Quantidade = i.Quantidade
                }).ToList(),
                Total = itens.Sum(i => i.Total),
                Endereco = endereco,
                Status = "Pendente"
            };

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
            return pedido;
        }
    }
}
