using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TP5KidsStore.Data;
using TP5KidsStore.Models;
using TP5KidsStore.Services;

namespace TP5KidsStore.Pages
{
    public class ProdutosModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly CarrinhoService _carrinhoService;

        public ProdutosModel(AppDbContext context, CarrinhoService carrinhoService)
        {
            _context = context;
            _carrinhoService = carrinhoService;
        }

        public IList<Produto> Produtos { get; set; }

        // Dicionário: ProdutoId => Quantidade no carrinho
        public Dictionary<int, int> QuantidadesNoCarrinho { get; set; } = new();

        public async Task OnGetAsync()
        {
            Produtos = await _context.Produtos
                                     .Include(p => p.Categoria)
                                     .ToListAsync();

            // Preenche QuantidadesNoCarrinho
            var itensCarrinho = _carrinhoService.ObterItens();
            QuantidadesNoCarrinho = itensCarrinho.ToDictionary(i => i.ProdutoId, i => i.Quantidade);
        }

        public IActionResult OnPostAdicionar(int id)
        {
            var produto = _context.Produtos.Find(id);
            if (produto != null)
            {
                _carrinhoService.AdicionarItem(produto);
            }
            return RedirectToPage();
        }
    }
}
