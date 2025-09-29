using Projeto3Camadas.Application.Contracts;
using Projeto3Camadas.Application.Dtos;
using Projeto3Camadas.Application.Entities;
using Projeto3Camadas.Application.Outputs;

namespace Projeto3Camadas.Application.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _repo;

        public PedidoService(IPedidoRepository repo) => _repo = repo;

        public async Task<PedidoOutput> CreateAsync(CreatePedidoInput input, CancellationToken ct = default)
        {
            if (input.Itens is null || input.Itens.Count == 0)
                throw new ArgumentException("Pedido precisa ter pelo menos um item.");

            var pedido = new Pedido
            {
                Numero = input.Numero.Trim(),
                Data = input.Data,
                Cliente = input.Cliente.Trim()
            };

            foreach (var it in input.Itens)
            {
                var subtotal = it.Quantidade * it.PrecoUnitario;
                pedido.Itens.Add(new ItemPedido
                {
                    Produto = it.Produto.Trim(),
                    Quantidade = it.Quantidade,
                    PrecoUnitario = it.PrecoUnitario,
                    Subtotal = subtotal
                });
                pedido.Total += subtotal;
            }

            await _repo.AddAsync(pedido, ct);
            await _repo.SaveChangesAsync(ct);

            return ToOutput(pedido);
        }

        public async Task<PedidoOutput?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var pedido = await _repo.GetByIdAsync(id, ct);
            return pedido is null ? null : ToOutput(pedido);
        }

        private static PedidoOutput ToOutput(Pedido p) =>
            new()
            {
                Id = p.Id,
                Numero = p.Numero,
                Data = p.Data,
                Cliente = p.Cliente,
                Total = p.Total,
                Itens = p.Itens.Select(i => new ItemOutput
                {
                    Id = i.Id,
                    Produto = i.Produto,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario,
                    Subtotal = i.Subtotal
                }).ToList()
            };
    }
}
