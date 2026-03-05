using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

public interface IFetchStockMovementsUseCase
{
    IAsyncEnumerable<StockMovement> ExecuteAsync(CancellationToken cancellationToken = default);
}
