using System.Data;
using Microsoft.Data.SqlClient;

namespace UTMmarket.Infrastructure.Persistence;

/// <summary>
/// Implementación de factoría para SQL Server siguiendo principios SOLID.
/// </summary>
/// <remarks>
/// Optimizado para .NET 10 y C# 14.
/// </remarks>
public sealed class SqlConnectionFactory : IDbConnectionFactory
{
    /// <summary>
    /// Cadena de conexión con validación mediante C# 14 'field'.
    /// </summary>
    public required string ConnectionString
    {
        get => field;
        set => field = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("La cadena de conexión no puede estar vacía.") 
            : value;
    }

    /// <inheritdoc />
    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
