namespace UTMmarket.Core.UseCases;

/// <summary>
/// Specific Use Case for updating a product's stock levels.
/// </summary>
public interface IUpdateProductStockUseCase
{
    /// <summary>
    /// Executes the business logic to update stock only.
    /// </summary>
    /// <param name="id">Product identifier.</param>
    /// <param name="newStock">New stock count.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the operation.</returns>
    ValueTask ExecuteAsync(int id, int newStock, CancellationToken cancellationToken = default);
}
