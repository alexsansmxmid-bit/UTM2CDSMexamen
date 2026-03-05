using System.Data;

namespace UTMmarket.Infrastructure.Persistence;

/// <summary>
/// Contrato para la creación de conexiones a la base de datos.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Crea e inicializa una nueva conexión a SQL Server.
    /// </summary>
    /// <returns>Una instancia abierta de IDbConnection.</returns>
    Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
}
