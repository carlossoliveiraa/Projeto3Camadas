using Ado_Api.Domain.Entities;
using Ado_Api.Infra.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Ado_Api.Infra.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly ConnectionFactory _factory;
        public PedidoRepository(ConnectionFactory factory) => _factory = factory;

        public async Task<int> InsertAsync(Pedido pedido, CancellationToken ct = default)
        {
            using var conn = _factory.Create();
            await conn.OpenAsync(ct);
            using var tx = await conn.BeginTransactionAsync(ct);

            try
            {
                // cabeçalho
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = (SqlTransaction)tx;
                    cmd.CommandText = @"INSERT INTO dbo.Pedidos (Numero, [Data], Cliente, Total)
                                    OUTPUT INSERTED.Id
                                    VALUES (@Numero, @Data, @Cliente, @Total);";
                    cmd.Parameters.Add(new SqlParameter("@Numero", SqlDbType.NVarChar, 30) { Value = pedido.Numero });
                    cmd.Parameters.Add(new SqlParameter("@Data", SqlDbType.DateTime2) { Value = pedido.Data });
                    cmd.Parameters.Add(new SqlParameter("@Cliente", SqlDbType.NVarChar, 120) { Value = pedido.Cliente });
                    cmd.Parameters.Add(new SqlParameter("@Total", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = pedido.Total });

                    pedido.Id = (int)(await cmd.ExecuteScalarAsync(ct))!;
                }

                // itens
                foreach (var it in pedido.Itens)
                {
                    using var cmd = conn.CreateCommand();
                    cmd.Transaction = (SqlTransaction)tx;
                    cmd.CommandText = @"INSERT INTO dbo.ItensPedido (PedidoId, Produto, Quantidade, PrecoUnitario)
                                    VALUES (@PedidoId, @Produto, @Quantidade, @PrecoUnitario);";
                    cmd.Parameters.Add(new SqlParameter("@PedidoId", SqlDbType.Int) { Value = pedido.Id });
                    cmd.Parameters.Add(new SqlParameter("@Produto", SqlDbType.NVarChar, 120) { Value = it.Produto });
                    cmd.Parameters.Add(new SqlParameter("@Quantidade", SqlDbType.Int) { Value = it.Quantidade });
                    cmd.Parameters.Add(new SqlParameter("@PrecoUnitario", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = it.PrecoUnitario });
                    await cmd.ExecuteNonQueryAsync(ct);
                }

                await tx.CommitAsync(ct);
                return pedido.Id;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        public async Task<Pedido?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            using var conn = _factory.Create();
            await conn.OpenAsync(ct);

            Pedido? ped = null;

            // pedido
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Numero, [Data], Cliente, Total FROM dbo.Pedidos WHERE Id=@Id;";
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });

                using var reader = await cmd.ExecuteReaderAsync(ct);
                if (await reader.ReadAsync(ct))
                {
                    ped = new Pedido
                    {
                        Id = reader.GetInt32(0),
                        Numero = reader.GetString(1),
                        Data = reader.GetDateTime(2),
                        Cliente = reader.GetString(3),
                        Total = reader.GetDecimal(4),
                        Itens = new()
                    };
                }
            }

            if (ped is null) return null;

            // itens
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Produto, Quantidade, PrecoUnitario FROM dbo.ItensPedido WHERE PedidoId=@Id;";
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });

                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    ped.Itens.Add(new ItemPedido
                    {
                        Id = reader.GetInt32(0),
                        PedidoId = id,
                        Produto = reader.GetString(1),
                        Quantidade = reader.GetInt32(2),
                        PrecoUnitario = reader.GetDecimal(3)
                    });
                }
            }

            return ped;
        }

        public async Task<List<Pedido>> ListAsync(int page, int pageSize, CancellationToken ct = default)
        {
            using var conn = _factory.Create();
            await conn.OpenAsync(ct);

            var skip = Math.Max(0, (page - 1) * pageSize);
            var pedidos = new List<Pedido>();
            var ids = new List<int>();

            // cabeçalhos
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT Id, Numero, [Data], Cliente, Total
                                FROM dbo.Pedidos
                                ORDER BY Id DESC
                                OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;";
                cmd.Parameters.Add(new SqlParameter("@Skip", SqlDbType.Int) { Value = skip });
                cmd.Parameters.Add(new SqlParameter("@Take", SqlDbType.Int) { Value = pageSize });

                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    var p = new Pedido
                    {
                        Id = reader.GetInt32(0),
                        Numero = reader.GetString(1),
                        Data = reader.GetDateTime(2),
                        Cliente = reader.GetString(3),
                        Total = reader.GetDecimal(4),
                        Itens = new()
                    };
                    pedidos.Add(p);
                    ids.Add(p.Id);
                }
            }

            if (ids.Count == 0) return pedidos;

            // itens (um round, depois agrupa em memória)
            var inClause = string.Join(",", ids);
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"SELECT Id, PedidoId, Produto, Quantidade, PrecoUnitario FROM dbo.ItensPedido WHERE PedidoId IN ({inClause});";
                using var reader = await cmd.ExecuteReaderAsync(ct);
                var map = pedidos.ToDictionary(x => x.Id);
                while (await reader.ReadAsync(ct))
                {
                    var it = new ItemPedido
                    {
                        Id = reader.GetInt32(0),
                        PedidoId = reader.GetInt32(1),
                        Produto = reader.GetString(2),
                        Quantidade = reader.GetInt32(3),
                        PrecoUnitario = reader.GetDecimal(4)
                    };
                    map[it.PedidoId].Itens.Add(it);
                }
            }

            return pedidos;
        }

        public async Task<bool> UpdateAsync(Pedido pedido, CancellationToken ct = default)
        {
            using var conn = _factory.Create();
            await conn.OpenAsync(ct);
            using var tx = await conn.BeginTransactionAsync(ct);

            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = (SqlTransaction)tx;
                    cmd.CommandText = @"UPDATE dbo.Pedidos
                                    SET Numero=@Numero, [Data]=@Data, Cliente=@Cliente, Total=@Total
                                    WHERE Id=@Id;";
                    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = pedido.Id });
                    cmd.Parameters.Add(new SqlParameter("@Numero", SqlDbType.NVarChar, 30) { Value = pedido.Numero });
                    cmd.Parameters.Add(new SqlParameter("@Data", SqlDbType.DateTime2) { Value = pedido.Data });
                    cmd.Parameters.Add(new SqlParameter("@Cliente", SqlDbType.NVarChar, 120) { Value = pedido.Cliente });
                    cmd.Parameters.Add(new SqlParameter("@Total", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = pedido.Total });

                    var rows = await cmd.ExecuteNonQueryAsync(ct);
                    if (rows == 0) { await tx.RollbackAsync(ct); return false; }
                }

                // estratégia simples: apaga e recria itens
                using (var del = conn.CreateCommand())
                {
                    del.Transaction = (SqlTransaction)tx;
                    del.CommandText = "DELETE FROM dbo.ItensPedido WHERE PedidoId=@Id;";
                    del.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = pedido.Id });
                    await del.ExecuteNonQueryAsync(ct);
                }

                foreach (var it in pedido.Itens)
                {
                    using var cmd = conn.CreateCommand();
                    cmd.Transaction = (SqlTransaction)tx;
                    cmd.CommandText = @"INSERT INTO dbo.ItensPedido (PedidoId, Produto, Quantidade, PrecoUnitario)
                                    VALUES (@PedidoId, @Produto, @Quantidade, @PrecoUnitario);";
                    cmd.Parameters.Add(new SqlParameter("@PedidoId", SqlDbType.Int) { Value = pedido.Id });
                    cmd.Parameters.Add(new SqlParameter("@Produto", SqlDbType.NVarChar, 120) { Value = it.Produto });
                    cmd.Parameters.Add(new SqlParameter("@Quantidade", SqlDbType.Int) { Value = it.Quantidade });
                    cmd.Parameters.Add(new SqlParameter("@PrecoUnitario", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = it.PrecoUnitario });
                    await cmd.ExecuteNonQueryAsync(ct);
                }

                await tx.CommitAsync(ct);
                return true;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            using var conn = _factory.Create();
            await conn.OpenAsync(ct);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM dbo.Pedidos WHERE Id=@Id;";
            cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
            var rows = await cmd.ExecuteNonQueryAsync(ct);
            return rows > 0;
        }
    }
}