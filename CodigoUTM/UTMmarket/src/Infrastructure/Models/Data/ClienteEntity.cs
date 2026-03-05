namespace UTMmarket.Infrastructure.Models.Data;

/// <summary>
/// Entidad de persistencia que representa la tabla dbo.Cliente.
/// Optimizada para Native AOT y mapeo manual vía SqlDataReader.
/// </summary>
public partial class ClienteEntity(int clienteId, string email)
{
    /// <summary>
    /// Identificador único del cliente (PK).
    /// </summary>
    public int ClienteID { get; init; } = clienteId;

    /// <summary>
    /// Correo electrónico (UQ).
    /// </summary>
    public string Email { get; init; } = email;

    /// <summary>
    /// Nombre completo del cliente.
    /// </summary>
    public string NombreCompleto { get; set; } = string.Empty;

    /// <summary>
    /// Estado del cliente.
    /// </summary>
    public bool Activo { get; set; } = true;
}
