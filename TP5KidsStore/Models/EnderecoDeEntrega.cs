namespace TP5KidsStore.Models
{
    public class EnderecoDeEntrega
    {
        public int EnderecoDeEntregaId { get; set; }
        public string Rua { get; set; } = null!;
        public string Numero { get; set; } = null!;
        public string Cidade { get; set; } = null!;
        public string Estado { get; set; } = null!;
        public string CEP { get; set; } = null!;
        public string Complemento { get; set; } = string.Empty;

        public int? PedidoId { get; set; }
        public Pedido? Pedido { get; set; }
    }
}
