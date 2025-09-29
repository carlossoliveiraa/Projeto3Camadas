namespace Projeto3Camadas.Application.Dtos
{
    public class CreateItemInput
    {
        public string Produto { get; set; } = default!;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }
}
