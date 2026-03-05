using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

/// <summary>
/// Use Case for filtering sales based on domain criteria.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    /// <summary>
    /// Executes the search logic using the provided filter.
    /// </summary>
    /// <param name="filter">Domain criteria for filtering.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An asynchronous stream of matching sales.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default);
}
