using UTMmarket.Core.Entities;
using UTMmarket.Core.Repositories;
using UTMmarket.Core.UseCases;

namespace UTMmarket.Application;

public sealed class FetchStockMovementsUseCaseImpl(IStockMovementRepository repository) : IFetchStockMovementsUseCase
{
    public IAsyncEnumerable<StockMovement> ExecuteAsync(CancellationToken cancellationToken = default)
        => repository.GetAllAsync(cancellationToken);
}
