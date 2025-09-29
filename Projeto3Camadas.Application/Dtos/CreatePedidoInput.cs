namespace Projeto3Camadas.Application.Dtos
{
    public class CreatePedidoInput
    {
        public string Numero { get; set; } = default!;
        public DateTime Data { get; set; }
        public string Cliente { get; set; } = default!;
        public List<CreateItemInput> Itens { get; set; } = new();
    }
}
