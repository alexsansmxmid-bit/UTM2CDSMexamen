namespace UTMmarket.Core.Entities;

/// <summary>
/// Representa un producto en el dominio de negocio.
/// Es una entidad pura, sin dependencias de infraestructura.
/// </summary>
public class Product(int productId, string name, string sku)
{
    /// <summary>
    /// Identificador único del producto (PK).
    /// </summary>
    public int ProductId { get; init; } = productId;

    /// <summary>
    /// Nombre del producto.
    /// </summary>
    public string Name { get; set; } = name;

    /// <summary>
    /// Código de Referencia (Stock Keeping Unit).
    /// </summary>
    public string Sku { get; set; } = sku;

    /// <summary>
    /// Marca del producto.
    /// </summary>
    public string? Brand { get; set; }

    /// <summary>
    /// Precio de venta del producto.
    /// Utiliza 'field' para aplicar una regla de negocio.
    /// </summary>
    public decimal Price
    {
        get => field;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("El precio no puede ser negativo.", nameof(Price));
            }
            field = value;
        }
    }

    /// <summary>
    /// Cantidad de unidades disponibles en inventario.
    /// Utiliza 'field' para aplicar una regla de negocio.
    /// </summary>
    public int Stock
    {
        get => field;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("El stock no puede ser negativo.", nameof(Stock));
            }
            field = value;
        }
    }
}
