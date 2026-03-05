using UTMmarket.Core.Entities;

namespace UTMmarket.Core.UseCases;

/// <summary>
/// Caso de uso para alertar sobre productos con bajo inventario.
/// </summary>
public interface ILowStockAlertUseCase
{
    /// <summary>
    /// Identifica productos cuyo stock es inferior o igual al umbral especificado.
    /// </summary>
    /// <param name="threshold">Cantidad de stock límite para la alerta.</param>
    /// <returns>Un flujo asíncrono de productos con bajo stock.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(int threshold);
}
