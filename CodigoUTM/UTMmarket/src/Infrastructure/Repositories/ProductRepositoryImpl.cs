using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Data.SqlClient;
using UTMmarket.Core.Entities;
using UTMmarket.Core.Repositories;
using UTMmarket.Infrastructure.Mappers;
using UTMmarket.Infrastructure.Models.Data;
using UTMmarket.Infrastructure.Persistence;

namespace UTMmarket.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de productos optimizada para Native AOT.
/// Utiliza mapeo manual mediante SqlDataReader para evitar la reflexión.
/// </summary>
public sealed class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand("SELECT ProductoID, SKU, Nombre, Marca, Precio, Stock FROM Producto", connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand("SELECT ProductoID, SKU, Nombre, Marca, Precio, Stock FROM Producto WHERE ProductoID = @id", connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        
        var sql = new StringBuilder("SELECT ProductoID, SKU, Nombre, Marca, Precio, Stock FROM Producto WHERE 1=1");
        var command = new SqlCommand();
        command.Connection = connection;

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            sql.Append(" AND Nombre LIKE @name");
            command.Parameters.AddWithValue("@name", $"%{filter.Name}%");
        }

        if (!string.IsNullOrWhiteSpace(filter.Sku))
        {
            sql.Append(" AND SKU = @sku");
            command.Parameters.AddWithValue("@sku", filter.Sku);
        }

        if (filter.MinPrice.HasValue)
        {
            sql.Append(" AND Precio >= @minPrice");
            command.Parameters.AddWithValue("@minPrice", filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            sql.Append(" AND Precio <= @maxPrice");
            command.Parameters.AddWithValue("@maxPrice", filter.MaxPrice.Value);
        }

        if (filter.MaxStock.HasValue)
        {
            sql.Append(" AND Stock <= @maxStock");
            command.Parameters.AddWithValue("@maxStock", filter.MaxStock.Value);
        }

        command.CommandText = sql.ToString();
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        var entity = product.ToEntity();
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(
            "INSERT INTO Producto (SKU, Nombre, Marca, Precio, Stock) VALUES (@sku, @nombre, @marca, @precio, @stock); SELECT SCOPE_IDENTITY();", 
            connection);

        command.Parameters.AddWithValue("@sku", entity.SKU);
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        // Nota: Si necesitáramos actualizar el ID en el objeto de dominio, lo haríamos aquí.
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var entity = product.ToEntity();
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(
            "UPDATE Producto SET Nombre = @nombre, Marca = @marca, Precio = @precio, Stock = @stock WHERE ProductoID = @id", 
            connection);

        command.Parameters.AddWithValue("@id", entity.ProductoID);
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateStockAsync(int id, int newStock, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand("UPDATE Producto SET Stock = @stock WHERE ProductoID = @id", connection);

        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@stock", newStock);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand("DELETE FROM Producto WHERE ProductoID = @id", connection);
        command.Parameters.AddWithValue("@id", id);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// Realiza el mapeo manual desde SqlDataReader a ProductoEntity.
    /// Este método es el núcleo de la compatibilidad con Native AOT.
    /// </summary>
    private static ProductoEntity MapFromReader(SqlDataReader reader)
    {
        return new ProductoEntity(
            reader.GetInt32(reader.GetOrdinal("ProductoID")),
            reader.GetString(reader.GetOrdinal("SKU"))
        )
        {
            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
            Marca = reader.IsDBNull(reader.GetOrdinal("Marca")) ? null : reader.GetString(reader.GetOrdinal("Marca")),
            Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
            Stock = reader.GetInt32(reader.GetOrdinal("Stock"))
        };
    }
}
