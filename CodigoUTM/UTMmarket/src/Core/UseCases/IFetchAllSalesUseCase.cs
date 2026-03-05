using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

/// <summary>
/// Use Case for retrieving the complete stream of sales.
/// </summary>
public interface IFetchAllSalesUseCase
{
    /// <summary>
    /// Executes the logic to stream all sales records.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An asynchronous stream of Sale aggregates.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken cancellationToken = default);
}
