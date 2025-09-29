using Projeto3Camadas.Application.Dtos;
using Projeto3Camadas.Application.Outputs;

namespace Projeto3Camadas.Application.Contracts
{
    public interface IPedidoService
    {
        Task<PedidoOutput> CreateAsync(CreatePedidoInput input, CancellationToken ct = default);
        Task<PedidoOutput?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
