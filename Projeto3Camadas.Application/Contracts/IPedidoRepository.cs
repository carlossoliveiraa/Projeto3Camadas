using Projeto3Camadas.Application.Entities;

namespace Projeto3Camadas.Application.Contracts
{
    public interface IPedidoRepository
    {
        Task AddAsync(Pedido pedido, CancellationToken ct = default);
        Task<Pedido?> GetByIdAsync(int id, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
