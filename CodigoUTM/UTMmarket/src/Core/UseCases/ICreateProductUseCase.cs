using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

/// <summary>
/// Use Case for registering a new product in the store.
/// </summary>
public interface ICreateProductUseCase
{
    /// <summary>
    /// Executes the business logic to validate and persist a new product.
    /// </summary>
    /// <param name="product">Domain product to create.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the operation.</returns>
    ValueTask ExecuteAsync(Product product, CancellationToken cancellationToken = default);
}
