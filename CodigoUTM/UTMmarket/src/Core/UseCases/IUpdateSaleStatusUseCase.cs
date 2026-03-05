using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

/// <summary>
/// Use Case for updating only the status of an existing sale.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Executes the transition logic for a sale status update.
    /// </summary>
    /// <param name="id">Sale identifier.</param>
    /// <param name="status">New status to apply.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the completion of the operation.</returns>
    ValueTask ExecuteAsync(int id, SaleStatus status, CancellationToken cancellationToken = default);
}
