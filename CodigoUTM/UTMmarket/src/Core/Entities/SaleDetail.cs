namespace UTMmarket.Core.Entities;

/// <summary>
/// Representa una línea de detalle en una venta.
/// </summary>
public class SaleDetail(Product product, int quantity)
{
    /// <summary>
    /// Producto asociado a este detalle de venta.
    /// </summary>
    public Product Product { get; init; } = product;

    /// <summary>
    /// Precio unitario del producto al momento de la venta.
    /// Se captura para preservar el precio histórico.
    /// </summary>
    public decimal UnitPrice { get; init; } = product.Price;

    /// <summary>
    /// Cantidad de unidades vendidas.
    /// </summary>
    public int Quantity { get; set; } = quantity;

    /// <summary>
    /// Propiedad calculada que retorna el total del detalle.
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;
}
