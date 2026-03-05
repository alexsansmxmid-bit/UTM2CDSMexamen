using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using UTMmarket.Core.Entities;
using UTMmarket.Core.Repositories;
using UTMmarket.Infrastructure.Mappers;
using UTMmarket.Infrastructure.Models.Data;
using UTMmarket.Infrastructure.Persistence;

namespace UTMmarket.Infrastructure.Repositories;

public sealed class StockMovementRepositoryImpl(IDbConnectionFactory connectionFactory) : IStockMovementRepository
{
    public async Task AddAsync(StockMovement movement, CancellationToken cancellationToken = default)
    {
        var entity = movement.ToEntity();
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(
            "INSERT INTO MovimientoInventario (ProductoID, TipoMovimiento, Cantidad, Fecha, Referencia) VALUES (@pId, @tipo, @cant, @fecha, @ref)", 
            connection);

        command.Parameters.AddWithValue("@pId", entity.ProductoID);
        command.Parameters.AddWithValue("@tipo", entity.TipoMovimiento);
        command.Parameters.AddWithValue("@cant", entity.Cantidad);
        command.Parameters.AddWithValue("@fecha", entity.Fecha);
        command.Parameters.AddWithValue("@ref", (object?)entity.Referencia ?? DBNull.Value);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async IAsyncEnumerable<StockMovement> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(@"
            SELECT m.MovimientoID, m.ProductoID, m.TipoMovimiento, m.Cantidad, m.Fecha, m.Referencia,
                   p.Nombre, p.SKU, p.Marca, p.Precio, p.Stock
            FROM MovimientoInventario m
            JOIN Producto p ON m.ProductoID = p.ProductoID
            ORDER BY m.Fecha DESC", connection);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var product = new Product(
                reader.GetInt32(reader.GetOrdinal("ProductoID")),
                reader.GetString(reader.GetOrdinal("Nombre")),
                reader.GetString(reader.GetOrdinal("SKU"))
            )
            {
                Brand = reader.IsDBNull(reader.GetOrdinal("Marca")) ? null : reader.GetString(reader.GetOrdinal("Marca")),
                Price = reader.GetDecimal(reader.GetOrdinal("Precio")),
                Stock = reader.GetInt32(reader.GetOrdinal("Stock"))
            };

            var entity = new MovimientoInventarioEntity(
                reader.GetInt32(reader.GetOrdinal("MovimientoID")),
                reader.GetInt32(reader.GetOrdinal("ProductoID"))
            )
            {
                TipoMovimiento = reader.GetString(reader.GetOrdinal("TipoMovimiento")),
                Cantidad = reader.GetInt32(reader.GetOrdinal("Cantidad")),
                Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                Referencia = reader.IsDBNull(reader.GetOrdinal("Referencia")) ? null : reader.GetString(reader.GetOrdinal("Referencia"))
            };

            yield return entity.ToDomain(product);
        }
    }
}
