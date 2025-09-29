namespace Projeto3Camadas.Application.Outputs
{
    public class PedidoOutput
    {
        public int Id { get; set; }
        public string Numero { get; set; } = default!;
        public DateTime Data { get; set; }
        public string Cliente { get; set; } = default!;
        public decimal Total { get; set; }

        public List<ItemOutput> Itens { get; set; } = new();
    }
}
