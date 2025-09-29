using Microsoft.EntityFrameworkCore;
using Projeto3Camadas.Application.Contracts;
using Projeto3Camadas.Application.Entities;

namespace Projeto3Camadas.Infra.Repositories
{
    public class EfPedidoRepository : IPedidoRepository
    {
        private readonly AppDbContext _ctx;

        public EfPedidoRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(Pedido pedido, CancellationToken ct = default)
            => await _ctx.Pedidos.AddAsync(pedido, ct);

        public async Task<Pedido?> GetByIdAsync(int id, CancellationToken ct = default)
            => await _ctx.Pedidos
                         .Include(p => p.Itens)
                         .FirstOrDefaultAsync(p => p.Id == id, ct);

        public Task SaveChangesAsync(CancellationToken ct = default)
            => _ctx.SaveChangesAsync(ct);
    }
}
