using UTMmarket.Core.Entities;
using UTMmarket.Core.Repositories;

namespace UTMmarket.Core.UseCases;

/// <summary>
/// Use Case for searching products based on dynamic filters.
/// </summary>
public interface ISearchProductsUseCase
{
    /// <summary>
    /// Executes the business logic to search products using criteria.
    /// </summary>
    /// <param name="filter">Search criteria record.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An asynchronous stream of matching products.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken = default);
}
