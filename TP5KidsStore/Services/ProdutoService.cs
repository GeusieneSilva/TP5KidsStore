using TP5KidsStore.Data;
using TP5KidsStore.Models;
using Microsoft.EntityFrameworkCore;

namespace TP5KidsStore.Services
{
    public class ProdutoService
    {
        private readonly AppDbContext _context;

        public ProdutoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Produto>> ObterProdutosPorCategoriaAsync(int categoriaId) => await _context.Produtos
                                 .Where(p => p.CategoriaId == categoriaId)
                                 .ToListAsync();
    }
}
