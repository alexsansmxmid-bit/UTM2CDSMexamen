using UTMmarket.Core.Entities;

namespace UTMmarket.Core.Repositories;

/// <summary>
/// Define los criterios de búsqueda para productos.
/// Implementado como un record para inmutabilidad y compatibilidad AOT.
/// </summary>
public record ProductFilter(
    string? Name = null,
    string? Sku = null,
    string? Brand = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int? MinStock = null,
    int? MaxStock = null
);

/// <summary>
/// Contrato para la persistencia y consulta de productos.
/// </summary>
/// <remarks>
/// Diseñado para Clean Architecture: utiliza únicamente tipos de dominio
/// y garantiza compatibilidad con Native AOT.
/// </remarks>
public interface IProductRepository
{
    /// <summary>
    /// Recupera todos los productos mediante streaming de datos.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Un flujo asíncrono de productos.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca un producto por su identificador único.
    /// </summary>
    /// <param name="id">ID del producto.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>El producto si existe, de lo contrario null.</returns>
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca productos que coincidan con los criterios especificados.
    /// </summary>
    /// <param name="filter">Objeto con criterios de búsqueda.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Un flujo asíncrono de productos que cumplen el filtro.</returns>
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra un nuevo producto en el sistema.
    /// </summary>
    /// <param name="product">Objeto de dominio a persistir.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Una tarea que representa la operación asíncrona.</returns>
    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza la información de un producto existente.
    /// </summary>
    /// <param name="product">Objeto de dominio con los cambios.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Una tarea que representa la operación asíncrona.</returns>
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Realiza una actualización atómica del stock de un producto.
    /// </summary>
    /// <param name="id">ID del producto.</param>
    /// <param name="newStock">Nueva cantidad en inventario.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Una tarea que representa la operación asíncrona.</returns>
    Task UpdateStockAsync(int id, int newStock, CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina un producto por su ID.
    /// </summary>
    /// <param name="id">ID del producto a eliminar.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Una tarea que representa la operación asíncrona.</returns>
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
