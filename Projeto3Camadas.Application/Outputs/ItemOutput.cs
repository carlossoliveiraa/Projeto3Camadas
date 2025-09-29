namespace Projeto3Camadas.Application.Outputs
{
    public class ItemOutput
    {
        public int Id { get; set; }
        public string Produto { get; set; } = default!;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}
