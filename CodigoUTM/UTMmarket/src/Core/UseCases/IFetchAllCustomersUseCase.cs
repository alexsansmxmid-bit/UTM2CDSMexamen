using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

public interface IFetchAllCustomersUseCase
{
    IAsyncEnumerable<Customer> ExecuteAsync(CancellationToken cancellationToken = default);
}
