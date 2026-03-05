namespace UTMmarket.Core.Entities;

/// <summary>
/// Define los posibles estados de una venta.
/// </summary>
public enum SaleStatus
{
    /// <summary>
    /// Venta en proceso, no finalizada.
    /// </summary>
    Pending,
    /// <summary>
    /// Venta completada y pagada.
    /// </summary>
    Completed,
    /// <summary>
    /// Venta cancelada.
    /// </summary>
    Cancelled
}
