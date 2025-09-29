using Ado_Api.Domain.Entities;

namespace Ado_Api.Infra.Repositories
{
    public interface IPedidoRepository
    {
        Task<int> InsertAsync(Pedido pedido, CancellationToken ct = default);
        Task<Pedido?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<List<Pedido>> ListAsync(int page, int pageSize, CancellationToken ct = default);
        Task<bool> UpdateAsync(Pedido pedido, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
