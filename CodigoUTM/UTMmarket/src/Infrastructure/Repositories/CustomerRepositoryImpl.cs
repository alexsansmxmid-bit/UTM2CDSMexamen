using System.Data;
using Microsoft.Data.SqlClient;
using UTMmarket.Core.Entities;
using UTMmarket.Core.Repositories;
using UTMmarket.Infrastructure.Mappers;
using UTMmarket.Infrastructure.Models.Data;
using UTMmarket.Infrastructure.Persistence;

namespace UTMmarket.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de clientes optimizada para Native AOT.
/// Utiliza mapeo manual mediante SqlDataReader para evitar la reflexión.
/// </summary>
public sealed class CustomerRepositoryImpl(IDbConnectionFactory connectionFactory) : ICustomerRepository
{
    public async Task<Customer?> GetByEmailAsync(string email)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand(
            "SELECT ClienteID, NombreCompleto, Email, Activo FROM Cliente WHERE Email = @email", 
            connection);
        
        command.Parameters.AddWithValue("@email", email);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async Task<int> AddAsync(Customer customer)
    {
        var entity = customer.ToEntity();
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand(
            "INSERT INTO Cliente (NombreCompleto, Email, Activo) VALUES (@nombre, @email, @activo); SELECT SCOPE_IDENTITY();", 
            connection);

        command.Parameters.AddWithValue("@nombre", entity.NombreCompleto);
        command.Parameters.AddWithValue("@email", entity.Email);
        command.Parameters.AddWithValue("@activo", entity.Activo);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async IAsyncEnumerable<Customer> GetAllAsync()
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand(
            "SELECT ClienteID, NombreCompleto, Email, Activo FROM Cliente ORDER BY NombreCompleto", 
            connection);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand(
            "SELECT ClienteID, NombreCompleto, Email, Activo FROM Cliente WHERE ClienteID = @id", 
            connection);
        
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    /// <summary>
    /// Realiza el mapeo manual desde SqlDataReader a ClienteEntity.
    /// Garantiza compatibilidad con Native AOT al evitar reflexión.
    /// </summary>
    private static ClienteEntity MapFromReader(SqlDataReader reader)
    {
        return new ClienteEntity(
            reader.GetInt32(reader.GetOrdinal("ClienteID")),
            reader.GetString(reader.GetOrdinal("Email"))
        )
        {
            NombreCompleto = reader.GetString(reader.GetOrdinal("NombreCompleto")),
            Activo = reader.GetBoolean(reader.GetOrdinal("Activo"))
        };
    }
}
