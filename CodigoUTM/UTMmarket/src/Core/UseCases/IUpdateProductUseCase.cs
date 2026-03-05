using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

/// <summary>
/// Use Case for modifying an existing product's information.
/// </summary>
public interface IUpdateProductUseCase
{
    /// <summary>
    /// Executes the business logic to update product details.
    /// </summary>
    /// <param name="product">Domain product with changes.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the operation.</returns>
    ValueTask ExecuteAsync(Product product, CancellationToken cancellationToken = default);
}
