using Microsoft.Data.SqlClient;

namespace Ado_Api.Infra.Data
{
    public sealed class ConnectionFactory
    {
        private readonly string _connectionString;
        public ConnectionFactory(string connectionString) => _connectionString = connectionString;

        public SqlConnection Create() => new SqlConnection(_connectionString);
    }
}
