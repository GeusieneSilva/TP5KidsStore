using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TP5KidsStore.Services;
using TP5KidsStore.Models;
using System.Collections.Generic;

namespace TP5KidsStore.Pages.Carrinho
{
    public class CarrinhoModel : PageModel
    {
        private readonly CarrinhoService _carrinhoService;

        public CarrinhoModel(CarrinhoService carrinhoService)
        {
            _carrinhoService = carrinhoService;
        }

        public List<CarrinhoItem> Itens { get; set; } = new List<CarrinhoItem>();
        public decimal Total { get; set; }

        public void OnGet()
        {
            Itens = _carrinhoService.ObterItens();
            Total = _carrinhoService.ObterTotal();
        }

        public IActionResult OnPostAdicionar(int id)
        {
            var item = _carrinhoService.ObterItens().FirstOrDefault(i => i.ProdutoId == id);
            if (item != null)
            {
                _carrinhoService.AdicionarItem(item.Produto);
            }
            return RedirectToPage();
        }

        public IActionResult OnPostRemover(int id)
        {
            _carrinhoService.RemoverItem(id);
            return RedirectToPage();
        }
    }
}
