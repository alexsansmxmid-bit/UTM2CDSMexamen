namespace UTMmarket.Infrastructure.Models.Data;

/// <summary>
/// Entidad de persistencia que representa la tabla dbo.Venta.
/// Optimizada para Native AOT y mapeo manual vía SqlDataReader.
/// </summary>
public partial class VentaEntity(int ventaId, string folio)
{
    /// <summary>
    /// Identificador único de la venta (PK).
    /// </summary>
    public int VentaID { get; init; } = ventaId;

    /// <summary>
    /// Folio o identificador de la transacción (VARCHAR 20 UNIQUE).
    /// </summary>
    public string Folio { get; init; } = folio;

    /// <summary>
    /// Fecha y hora de la transacción (DATETIME).
    /// </summary>
    public DateTime FechaVenta { get; set; } = DateTime.Now;

    /// <summary>
    /// Estado actual de la venta (INT: 0=Pending, 1=Completed, 2=Cancelled).
    /// </summary>
    public int Estado { get; set; } = 0;

    /// <summary>
    /// Identificador del cliente (FK opcional).
    /// </summary>
    public int? ClienteID { get; set; }
}
