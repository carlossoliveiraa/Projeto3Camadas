namespace Ado_Api.Domain.Entities
{
    public class Pedido
    {
        public int Id { get; set; }
        public string Numero { get; set; } = default!;
        public DateTime Data { get; set; }
        public string Cliente { get; set; } = default!;
        public decimal Total { get; set; }
        public List<ItemPedido> Itens { get; set; } = new();

        public void RecalcularTotal()
        {
            Total = Itens.Sum(i => i.Subtotal());
        }
    }
}
