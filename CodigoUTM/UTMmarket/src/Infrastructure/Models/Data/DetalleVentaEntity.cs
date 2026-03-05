namespace UTMmarket.Infrastructure.Models.Data;

/// <summary>
/// Entidad de persistencia que representa la tabla dbo.DetalleVenta.
/// Optimizada para Native AOT y mapeo manual vía SqlDataReader.
/// </summary>
public partial class DetalleVentaEntity(int detalleVentaId, int ventaId, int productoId)
{
    /// <summary>
    /// Identificador único del detalle (PK).
    /// </summary>
    public int DetalleVentaID { get; init; } = detalleVentaId;

    /// <summary>
    /// Referencia a la venta (FK).
    /// </summary>
    public int VentaID { get; init; } = ventaId;

    /// <summary>
    /// Referencia al producto (FK).
    /// </summary>
    public int ProductoID { get; init; } = productoId;

    /// <summary>
    /// Cantidad de unidades vendidas (INT).
    /// Validación mediante C# 14 'field' keyword.
    /// </summary>
    public int Cantidad
    {
        get => field;
        set => field = value > 0 ? value : throw new ArgumentException("La cantidad debe ser mayor a cero.");
    }

    /// <summary>
    /// Precio unitario histórico al momento de la venta (DECIMAL 19,4).
    /// </summary>
    public decimal PrecioUnitario
    {
        get => field;
        set => field = value >= 0 ? value : throw new ArgumentException("El precio unitario no puede ser negativo.");
    }
}
