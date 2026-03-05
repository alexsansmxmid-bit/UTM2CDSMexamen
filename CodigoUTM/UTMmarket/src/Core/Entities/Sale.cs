using System.Collections.ObjectModel;

namespace UTMmarket.Core.Entities;

/// <summary>
/// Representa el agregado de una Venta, que contiene los detalles
/// y la información general de la transacción.
/// </summary>
public class Sale(int saleId, string folio)
{
    /// <summary>
    /// Identificador único de la venta (PK).
    /// </summary>
    public int SaleId { get; init; } = saleId;

    /// <summary>
    /// Folio o identificador de la transacción.
    /// </summary>
    public string Folio { get; set; } = folio;

    /// <summary>
    /// Fecha y hora en que se realizó la venta.
    /// Se inicializa automáticamente al crear la instancia.
    /// </summary>
    public DateTime SaleDate { get; init; } = DateTime.Now;

    /// <summary>
    /// Estado actual de la venta (Pendiente, Completada, Cancelada).
    /// </summary>
    public SaleStatus Status { get; set; } = SaleStatus.Pending;

    /// <summary>
    /// Cliente asociado a la venta.
    /// </summary>
    public Customer? Customer { get; set; }

    /// <summary>
    /// Colección de detalles que componen la venta.
    /// </summary>
    public Collection<SaleDetail> Details { get; set; } = new();

    /// <summary>
    /// Propiedad calculada que suma el número total de ítems en la venta.
    /// </summary>
    public int TotalItems => Details.Sum(d => d.Quantity);

    /// <summary>
    /// Propiedad calculada que retorna el monto total de la venta.
    /// </summary>
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);
}
