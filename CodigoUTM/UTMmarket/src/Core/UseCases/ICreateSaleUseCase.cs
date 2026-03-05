using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

/// <summary>
/// Use Case for creating and persisting a new sale transaction.
/// </summary>
public interface ICreateSaleUseCase
{
    /// <summary>
    /// Orchestrates the validation and creation of a new sale aggregate.
    /// </summary>
    /// <param name="sale">The domain sale object to create.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The persisted sale aggregate with generated identity.</returns>
    ValueTask<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default);
}
