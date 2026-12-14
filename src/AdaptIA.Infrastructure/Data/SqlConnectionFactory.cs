using System.Data;
using AdaptIA.Application.Interfaces.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AdaptIA.Infrastructure.Data;

public sealed class SqlConnectionFactory(IConfiguration configuration) : ISqlConnectionFactory
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não encontrada.");

    public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}
