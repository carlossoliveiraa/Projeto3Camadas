using Ado_Api.Domain.Entities;
using Ado_Api.Infra.Repositories;

namespace Ado_Api.Aplicacacao.Services
{
    public class PedidoService
    {
        private readonly IPedidoRepository _repo;
        public PedidoService(IPedidoRepository repo) => _repo = repo;

        public async Task<int> CriarAsync(Pedido pedido, CancellationToken ct = default)
        {
            if (pedido.Itens.Count == 0) throw new ArgumentException("Pedido precisa de pelo menos um item.");
            pedido.RecalcularTotal();
            return await _repo.InsertAsync(pedido, ct);
        }

        public Task<Pedido?> ObterAsync(int id, CancellationToken ct = default)
            => _repo.GetByIdAsync(id, ct);

        public Task<List<Pedido>> ListarAsync(int page, int pageSize, CancellationToken ct = default)
            => _repo.ListAsync(page, pageSize, ct);

        public async Task<bool> AtualizarAsync(Pedido pedido, CancellationToken ct = default)
        {
            if (pedido.Itens.Count == 0) throw new ArgumentException("Pedido precisa de pelo menos um item.");
            pedido.RecalcularTotal();
            return await _repo.UpdateAsync(pedido, ct);
        }

        public Task<bool> ExcluirAsync(int id, CancellationToken ct = default)
            => _repo.DeleteAsync(id, ct);
    }
}
