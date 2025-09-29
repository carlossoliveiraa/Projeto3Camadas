namespace Projeto3Camadas.Application.Entities
{
    public class Pedido
    {
        public int Id { get; set; }
        public string Numero { get; set; } = default!;        // ex: "PED-2025-0001"
        public DateTime Data { get; set; }                    // data do pedido
        public string Cliente { get; set; } = default!;       // nome do cliente
        public decimal Total { get; set; }                    // total do pedido (somatório dos itens)

        public List<ItemPedido> Itens { get; set; } = new();
    }
}
