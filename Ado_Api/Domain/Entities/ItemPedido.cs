namespace Ado_Api.Domain.Entities
{
    public class ItemPedido
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public string Produto { get; set; } = default!;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }

        public decimal Subtotal() => Quantidade * PrecoUnitario;
    }
}
