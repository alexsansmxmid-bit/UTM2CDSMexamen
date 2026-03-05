using UTMmarket.Core.Entities;
using UTMmarket.Infrastructure.Models.Data;

namespace UTMmarket.Infrastructure.Mappers;

public static class StockMovementMapper
{
    public static StockMovement ToDomain(this MovimientoInventarioEntity entity, Product product)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(product);

        return new StockMovement
        {
            MovementId = entity.MovimientoID,
            Product = product,
            Type = entity.TipoMovimiento == "INGRESO" ? MovementType.Income : MovementType.Outcome,
            Quantity = entity.Cantidad,
            Date = entity.Fecha,
            Reference = entity.Referencia
        };
    }

    public static MovimientoInventarioEntity ToEntity(this StockMovement domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        return new MovimientoInventarioEntity(domain.MovementId, domain.Product.ProductId)
        {
            TipoMovimiento = domain.Type == MovementType.Income ? "INGRESO" : "EGRESO",
            Cantidad = domain.Quantity,
            Fecha = domain.Date,
            Referencia = domain.Reference
        };
    }
}
