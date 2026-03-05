using UTMmarket.Core.Entities;

namespace UTMmarket.Core.Repositories;

/// <summary>
/// Contract for persistence and retrieval of the Sale Aggregate Root.
/// </summary>
/// <remarks>
/// Optimized for .NET 10 Streaming and Native AOT compatibility.
/// </remarks>
public interface ISaleRepository
{
    /// <summary>
    /// Retrieves all sales using asynchronous streaming.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for cooperative cancellation.</param>
    /// <returns>An asynchronous stream of Sale aggregates.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a specific sale by its unique identifier, including all its details.
    /// </summary>
    /// <param name="id">The unique ID of the sale.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The Sale aggregate if found; otherwise, null.</returns>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds sales that match the specified filtering criteria.
    /// </summary>
    /// <param name="filter">The criteria to filter sales.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An asynchronous stream of matching Sale aggregates.</returns>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new sale aggregate into the system.
    /// </summary>
    /// <param name="sale">The Sale aggregate root to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The persisted Sale aggregate with its generated identity.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing sale aggregate and its associated details.
    /// </summary>
    /// <param name="sale">The Sale aggregate root with updated information.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancels a sale by updating its status.
    /// </summary>
    /// <param name="id">The ID of the sale to cancel.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task CancelAsync(int id, CancellationToken cancellationToken = default);
}
