using System.Collections.Generic;

namespace TP5KidsStore.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Senha { get; set; } = null!; 
        public string Telefone { get; set; } = null!;

        public List<Pedido> Pedidos { get; set; } = new List<Pedido>();
    }
}
