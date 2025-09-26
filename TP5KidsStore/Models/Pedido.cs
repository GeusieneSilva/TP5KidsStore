using System;
using System.Collections.Generic;
using System.Linq;

namespace TP5KidsStore.Models
{
    public class Pedido
    {
        public int PedidoId { get; set; }      
        public int UsuarioId { get; set; }   
        public Usuario Usuario { get; set; } 

        public DateTime DataPedido { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pendente";
        public string FormaPagamento { get; set; } = string.Empty;
        public string NumeroPedido { get; set; }    // número único do pedido

        public List<PedidoItem> Itens { get; set; } = new List<PedidoItem>();

        // Total 
        public decimal Total { get; set; }

        // Endereço de entrega
        public int? EnderecoDeEntregaId { get; set; }
        public EnderecoDeEntrega Endereco { get; set; }

        public Pedido()
        {
            NumeroPedido = GerarNumero();
        }

        // Gera número único do pedido
        public string GerarNumero() =>
            $"PED-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 6).ToUpper()}";

        // Confirma pedido, calculando o total
        public void Confirmar()
        {
            Total = CalcularTotal();
            Status = "Confirmado";
        }

        // Estima entrega em 7 dias
        public DateTime EstimarEntrega() => DataPedido.AddDays(7);

        // Verifica se há itens no pedido
        public bool TemItens() => Itens != null && Itens.Count > 0;

        // Recalcula o total dinamicamente
        public decimal CalcularTotal()
        {
            return Itens?.Sum(i => i.Subtotal) ?? 0;
        }
    }
}
