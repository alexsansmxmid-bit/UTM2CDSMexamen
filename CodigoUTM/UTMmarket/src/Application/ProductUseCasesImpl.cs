using UTMmarket.Core.Entities;
using UTMmarket.Core.Repositories;
using UTMmarket.Core.UseCases;

namespace UTMmarket.Application;

public sealed class GetAllProductsUseCaseImpl(IProductRepository repository) : IGetAllProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(CancellationToken cancellationToken = default) 
        => repository.GetAllAsync(cancellationToken);
}

public sealed class GetProductByIdUseCaseImpl(IProductRepository repository) : IGetProductByIdUseCase
{
    public async ValueTask<Product?> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0) throw new ArgumentException("Invalid product ID.", nameof(id));
        return await repository.GetByIdAsync(id, cancellationToken);
    }
}

public sealed class SearchProductsUseCaseImpl(IProductRepository repository) : ISearchProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken = default)
        => repository.FindAsync(filter, cancellationToken);
}

public sealed class CreateProductUseCaseImpl(
    IProductRepository repository,
    IStockMovementRepository movementRepository) : ICreateProductUseCase
{
    public async ValueTask ExecuteAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        
        // Validación de negocio: SKU debe tener formato
        if (string.IsNullOrWhiteSpace(product.Sku)) throw new InvalidOperationException("Product SKU is required.");
        
        await repository.AddAsync(product, cancellationToken);

        // Registrar movimiento de ingreso inicial
        if (product.Stock > 0)
        {
            await movementRepository.AddAsync(new StockMovement
            {
                Product = product,
                Type = MovementType.Income,
                Quantity = product.Stock,
                Date = DateTime.Now,
                Reference = "Initial Stock"
            }, cancellationToken);
        }
    }
}

public sealed class UpdateProductUseCaseImpl(IProductRepository repository) : IUpdateProductUseCase
{
    public async ValueTask ExecuteAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (product.ProductId <= 0) throw new ArgumentException("Product must have a valid ID for updates.");
        
        await repository.UpdateAsync(product, cancellationToken);
    }
}

public sealed class UpdateProductStockUseCaseImpl(IProductRepository repository) : IUpdateProductStockUseCase
{
    public async ValueTask ExecuteAsync(int id, int newStock, CancellationToken cancellationToken = default)
    {
        if (id <= 0) throw new ArgumentException("Invalid product ID.");
        if (newStock < 0) throw new ArgumentException("Stock cannot be negative.");
        
        await repository.UpdateStockAsync(id, newStock, cancellationToken);
    }
}
