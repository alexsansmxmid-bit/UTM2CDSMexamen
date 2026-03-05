using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

/// <summary>
/// Use Case for retrieving all products from the system.
/// </summary>
public interface IGetAllProductsUseCase
{
    /// <summary>
    /// Executes the business logic to get all available products.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for safe interruption.</param>
    /// <returns>An asynchronous stream of domain products.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken cancellationToken = default);
}
