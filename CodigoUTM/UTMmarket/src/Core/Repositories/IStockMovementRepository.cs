using UTMmarket.Core.Entities;

namespace UTMmarket.Core.Repositories;

public interface IStockMovementRepository
{
    Task AddAsync(StockMovement movement, CancellationToken cancellationToken = default);
    IAsyncEnumerable<StockMovement> GetAllAsync(CancellationToken cancellationToken = default);
}
