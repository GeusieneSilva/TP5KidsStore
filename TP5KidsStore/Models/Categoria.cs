using System.Collections.Generic;

namespace TP5KidsStore.Models
{
    public class Categoria
    {
        public int CategoriaId { get; set; }
        public string Nome { get; set; } = null!;
        public List<Produto> Produtos { get; set; } = new List<Produto>();
    }
}
