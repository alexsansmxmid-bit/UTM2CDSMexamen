using UTMmarket.Core.Entities;
using UTMmarket.Core.Repositories;
using UTMmarket.Core.UseCases;

namespace UTMmarket.Application;

public sealed class CreateCustomerUseCaseImpl(ICustomerRepository repository) : ICreateCustomerUseCase
{
    public async ValueTask<int> ExecuteAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(customer);
        
        var existing = await repository.GetByEmailAsync(customer.Email);
        if (existing != null) throw new InvalidOperationException("A customer with this email already exists.");

        return await repository.AddAsync(customer);
    }
}

public sealed class FetchAllCustomersUseCaseImpl(ICustomerRepository repository) : IFetchAllCustomersUseCase
{
    public IAsyncEnumerable<Customer> ExecuteAsync(CancellationToken cancellationToken = default)
        => repository.GetAllAsync();
}
