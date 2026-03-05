using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

/// <summary>
/// Use Case for finding a single product by its unique identifier.
/// </summary>
public interface IGetProductByIdUseCase
{
    /// <summary>
    /// Executes the business logic to find a product.
    /// </summary>
    /// <param name="id">Product identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The domain product or null if not found.</returns>
    ValueTask<Product?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}
