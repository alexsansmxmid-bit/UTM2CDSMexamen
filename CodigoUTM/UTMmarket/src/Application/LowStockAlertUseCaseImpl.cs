using UTMmarket.Core.Entities;
using UTMmarket.Core.Repositories;
using UTMmarket.Core.UseCases;

namespace UTMmarket.Application;

/// <summary>
/// Implementación del caso de uso de alerta de bajo stock.
/// </summary>
/// <remarks>
/// Utiliza IAsyncEnumerable para un flujo de datos eficiente en memoria.
/// </remarks>
public sealed class LowStockAlertUseCaseImpl(IProductRepository productRepository) : ILowStockAlertUseCase
{
    /// <inheritdoc />
    public IAsyncEnumerable<Product> ExecuteAsync(int threshold)
    {
        // Se utiliza el filtro de repositorio para delegar la carga a la base de datos
        // y mantener un consumo de memoria bajo en la aplicación.
        var filter = new ProductFilter(MaxStock: threshold);
        
        return productRepository.FindAsync(filter);
    }
}
