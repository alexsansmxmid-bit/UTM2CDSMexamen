using UTMmarket.Core.Entities;

namespace UTMmarket.Core.Repositories;

/// <summary>
/// Contrato para la persistencia de clientes.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Busca un cliente por su dirección de correo electrónico.
    /// </summary>
    /// <param name="email">Email a buscar.</param>
    /// <returns>El cliente encontrado o null.</returns>
    Task<Customer?> GetByEmailAsync(string email);

    /// <summary>
    /// Registra un nuevo cliente en el sistema.
    /// </summary>
    /// <param name="customer">Entidad de cliente a persistir.</param>
    /// <returns>El ID del cliente generado.</returns>
    Task<int> AddAsync(Customer customer);

    /// <summary>
    /// Obtiene todos los clientes registrados.
    /// </summary>
    /// <returns>Una lista de clientes.</returns>
    IAsyncEnumerable<Customer> GetAllAsync();

    /// <summary>
    /// Busca un cliente por su identificador.
    /// </summary>
    Task<Customer?> GetByIdAsync(int id);
}
