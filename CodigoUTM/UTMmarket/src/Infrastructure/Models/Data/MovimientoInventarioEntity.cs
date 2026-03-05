namespace UTMmarket.Infrastructure.Models.Data;

/// <summary>
/// Entidad de persistencia que representa la tabla dbo.MovimientoInventario.
/// </summary>
public partial class MovimientoInventarioEntity(int movimientoId, int productoId)
{
    public int MovimientoID { get; init; } = movimientoId;
    public int ProductoID { get; init; } = productoId;
    public string TipoMovimiento { get; set; } = string.Empty; // 'INGRESO' o 'EGRESO'
    public int Cantidad { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public string? Referencia { get; set; }
}
