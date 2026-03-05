using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

/// <summary>
/// Use Case for retrieving a single sale by its unique identifier.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    /// <summary>
    /// Executes the logic to find a specific sale including its details.
    /// </summary>
    /// <param name="id">Sale unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The Sale aggregate if found; otherwise, null.</returns>
    ValueTask<Sale?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}
