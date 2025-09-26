using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TP5KidsStore.Data;
using TP5KidsStore.Models;
using TP5KidsStore.Services;

namespace TP5KidsStore.Pages.Pedidos
{
    public class FinalizarCompraModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly CarrinhoService _carrinhoService;

        public FinalizarCompraModel(AppDbContext context, CarrinhoService carrinhoService)
        {
            _context = context;
            _carrinhoService = carrinhoService;
        }

        [BindProperty]
        public EnderecoDeEntrega Endereco { get; set; } = new EnderecoDeEntrega();

        [BindProperty]
        public string FormaPagamento { get; set; } = "Pix"; // Valor padrão

        public List<CarrinhoItem> Itens { get; set; } = new List<CarrinhoItem>();

        public decimal Total => Itens.Sum(i => i.Total);

        public IActionResult OnGet()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToPage("/Usuarios/Login");

            Itens = _carrinhoService.ObterItens();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToPage("/Usuarios/Login");

            var carrinhoItens = _carrinhoService.ObterItens();
            if (!carrinhoItens.Any())
            {
                TempData["Erro"] = "O carrinho está vazio!";
                return RedirectToPage("/Produtos");
            }

            // Cria novo pedido incluindo a forma de pagamento
            var pedido = new Pedido
            {
                UsuarioId = usuarioId.Value,
                Status = "Confirmado",
                Endereco = Endereco,
                FormaPagamento = FormaPagamento,
                Itens = carrinhoItens.Select(ci => new PedidoItem
                {
                    ProdutoId = ci.ProdutoId,
                    Quantidade = ci.Quantidade
                }).ToList(),
                Total = carrinhoItens.Sum(ci => ci.Total)
            };

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            _carrinhoService.LimparCarrinho();

            return RedirectToPage("Confirmacao", new { numeroPedido = pedido.NumeroPedido });
        }
    }
}
