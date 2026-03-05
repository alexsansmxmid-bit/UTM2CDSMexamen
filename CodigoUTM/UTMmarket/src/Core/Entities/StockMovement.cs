namespace UTMmarket.Core.Entities;

/// <summary>
/// Define los tipos de movimientos de inventario.
/// </summary>
public enum MovementType
{
    Income, // INGRESO
    Outcome // EGRESO
}

/// <summary>
/// Representa un movimiento de stock de un producto.
/// </summary>
public class StockMovement
{
    public int MovementId { get; set; }
    public required Product Product { get; set; }
    public required MovementType Type { get; set; }
    public required int Quantity { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string? Reference { get; set; }
}
