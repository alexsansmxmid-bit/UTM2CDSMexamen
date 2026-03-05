using UTMmarket.Core.Entities;
using UTMmarket.Core.Repositories;
using UTMmarket.Core.UseCases;

namespace UTMmarket.Application;

public sealed class FetchAllSalesUseCaseImpl(ISaleRepository repository) : IFetchAllSalesUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken cancellationToken = default)
        => repository.GetAllAsync(cancellationToken);
}

public sealed class FetchSaleByIdUseCaseImpl(ISaleRepository repository) : IFetchSaleByIdUseCase
{
    public async ValueTask<Sale?> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0) throw new ArgumentException("Invalid sale ID.");
        return await repository.GetByIdAsync(id, cancellationToken);
    }
}

public sealed class FetchSalesByFilterUseCaseImpl(ISaleRepository repository) : IFetchSalesByFilterUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default)
        => repository.FindAsync(filter, cancellationToken);
}

public sealed class CreateSaleUseCaseImpl(
    ISaleRepository saleRepository, 
    IProductRepository productRepository,
    IStockMovementRepository movementRepository) : ICreateSaleUseCase
{
    public async ValueTask<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sale);
        
        if (sale.Details.Count == 0) throw new InvalidOperationException("A sale must have at least one item.");

        // Lógica de validación de negocio: Verificar stock antes de confirmar
        foreach (var detail in sale.Details)
        {
            var product = await productRepository.GetByIdAsync(detail.Product.ProductId, cancellationToken);
            if (product == null) throw new InvalidOperationException($"Product {detail.Product.Sku} not found.");
            if (product.Stock < detail.Quantity) 
                throw new InvalidOperationException($"Insufficient stock for product {product.Name}. Available: {product.Stock}");
        }

        var createdSale = await saleRepository.AddAsync(sale, cancellationToken);
        
        // Actualizar stock y registrar movimientos después de la venta exitosa
        foreach (var detail in createdSale.Details)
        {
            int updatedStock = detail.Product.Stock - detail.Quantity;
            await productRepository.UpdateStockAsync(detail.Product.ProductId, updatedStock, cancellationToken);

            // Registrar movimiento de egreso
            await movementRepository.AddAsync(new StockMovement
            {
                Product = detail.Product,
                Type = MovementType.Outcome,
                Quantity = detail.Quantity,
                Date = DateTime.Now,
                Reference = $"Venta: {createdSale.Folio}"
            }, cancellationToken);
        }

        return createdSale;
    }
}

public sealed class UpdateSaleStatusUseCaseImpl(ISaleRepository repository) : IUpdateSaleStatusUseCase
{
    public async ValueTask ExecuteAsync(int id, SaleStatus status, CancellationToken cancellationToken = default)
    {
        if (id <= 0) throw new ArgumentException("Invalid sale ID.");
        
        // Aquí se podrían añadir reglas de transición de estados
        await repository.CancelAsync(id, cancellationToken); // Por ahora mapeado a Cancel si el flujo lo requiere
    }
}
