using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

public interface ICreateCustomerUseCase
{
    ValueTask<int> ExecuteAsync(Customer customer, CancellationToken cancellationToken = default);
}
