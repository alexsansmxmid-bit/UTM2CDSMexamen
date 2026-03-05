namespace UTMmarket.Infrastructure.Models.Data;

/// <summary>
/// Entidad de persistencia que representa la tabla dbo.Producto.
/// Optimizada para Native AOT y mapeo manual vía SqlDataReader.
/// </summary>
public partial class ProductoEntity(int productoId, string sku)
{
    /// <summary>
    /// Identificador único del producto (PK).
    /// </summary>
    public int ProductoID { get; init; } = productoId;

    /// <summary>
    /// Código de Referencia Único (Stock Keeping Unit).
    /// </summary>
    public string SKU { get; init; } = sku;

    /// <summary>
    /// Nombre del producto (NVARCHAR 100).
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Marca del producto (NVARCHAR 50).
    /// </summary>
    public string? Marca { get; set; }

    /// <summary>
    /// Precio unitario (DECIMAL 19,4).
    /// Validación mediante C# 14 'field' keyword.
    /// </summary>
    public decimal Precio
    {
        get => field;
        set => field = value >= 0 ? value : throw new ArgumentException("El precio no puede ser negativo.");
    }

    /// <summary>
    /// Cantidad en inventario (INT).
    /// Validación mediante C# 14 'field' keyword.
    /// </summary>
    public int Stock
    {
        get => field;
        set => field = value >= 0 ? value : throw new ArgumentException("El stock no puede ser negativo.");
    }
}
