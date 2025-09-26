using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TP5KidsStore.Data;
using TP5KidsStore.Models;

namespace TP5KidsStore.Pages.Pedidos
{
    public class ConfirmacaoModel : PageModel
    {
        private readonly AppDbContext _context;

        public ConfirmacaoModel(AppDbContext context)
        {
            _context = context; // inicializa o campo apenas uma vez
        }

        public Pedido PedidoModel { get; set; } = null!; // evita warnings de non-nullable

        public async Task OnGetAsync(string numeroPedido)
        {
            PedidoModel = await _context.Pedidos
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .Include(p => p.Endereco)
                .FirstOrDefaultAsync(p => p.NumeroPedido == numeroPedido)
                ?? throw new InvalidOperationException("Pedido não encontrado.");
        }
    }
}
