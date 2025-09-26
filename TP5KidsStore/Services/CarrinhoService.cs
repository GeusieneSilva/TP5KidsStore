using Microsoft.AspNetCore.Http;
using TP5KidsStore.Models;
using TP5KidsStore.Helpers;
using System.Collections.Generic;
using System.Linq;

namespace TP5KidsStore.Services
{
    public class CarrinhoService
    {
        private readonly ISession _session;
        private const string CarrinhoKey = "Carrinho";

        public CarrinhoService(IHttpContextAccessor httpContextAccessor)
        {
            _session = httpContextAccessor.HttpContext!.Session;
        }

        // Retorna itens do carrinho
        public List<CarrinhoItem> ObterItens()
        {
            return _session.GetObjectFromJson<List<CarrinhoItem>>(CarrinhoKey) ?? new List<CarrinhoItem>();
        }

        // Adiciona ou aumenta a quantidade
        public void AdicionarItem(Produto produto, int quantidade = 1)
        {
            var carrinho = ObterItens();
            var item = carrinho.FirstOrDefault(i => i.ProdutoId == produto.ProdutoId);
            if (item != null)
            {
                item.Quantidade += quantidade;
            }
            else
            {
                carrinho.Add(new CarrinhoItem
                {
                    ProdutoId = produto.ProdutoId,
                    Produto = produto,
                    Quantidade = quantidade
                });
            }
            SalvarCarrinho(carrinho);
        }

        // Remove item do carrinho
        public void RemoverItem(int produtoId)
        {
            var carrinho = ObterItens();
            var item = carrinho.FirstOrDefault(i => i.ProdutoId == produtoId);
            if (item != null)
            {
                carrinho.Remove(item);
                SalvarCarrinho(carrinho);
            }
        }

        // Calcula total do carrinho
        public decimal ObterTotal()
        {
            return ObterItens().Sum(i => i.Total);
        }

        // Salva na sessão
        private void SalvarCarrinho(List<CarrinhoItem> carrinho)
        {
            _session.SetObjectAsJson(CarrinhoKey, carrinho);
        }

        // Limpa o carrinho
        public void LimparCarrinho()
        {
            _session.Remove(CarrinhoKey);
        }
    }
}
