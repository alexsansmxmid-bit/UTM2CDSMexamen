using System.Collections.ObjectModel;
using UTMmarket.Core.Entities;
using UTMmarket.Infrastructure.Models.Data;

namespace UTMmarket.Infrastructure.Mappers;

/// <summary>
/// Orquestador de mapeo estático para el agregado de Ventas.
/// Diseñado para alto rendimiento y compatibilidad con Native AOT.
/// </summary>
public static class SaleMapper
{
    #region To Domain

    /// <summary>
    /// Transforma una VentaEntity y sus detalles en un objeto de dominio Sale.
    /// </summary>
    /// <param name="entity">Entidad de cabecera de venta.</param>
    /// <param name="details">Colección de entidades de detalle.</param>
    /// <param name="productResolver">Función para resolver el objeto Product a partir de su ID.</param>
    /// <param name="customerResolver">Función opcional para resolver el objeto Customer a partir de su ID.</param>
    public static Sale ToDomain(this VentaEntity entity, IEnumerable<DetalleVentaEntity>? details = null, Func<int, Product>? productResolver = null, Func<int, Customer>? customerResolver = null)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var sale = new Sale(entity.VentaID, entity.Folio)
        {
            SaleDate = entity.FechaVenta,
            Status = (SaleStatus)entity.Estado
        };

        if (entity.ClienteID.HasValue && customerResolver is not null)
        {
            sale.Customer = customerResolver(entity.ClienteID.Value);
        }

        if (details is not null && productResolver is not null)
        {
            foreach (var detailEntity in details)
            {
                var product = productResolver(detailEntity.ProductoID);
                var detail = new SaleDetail(product, detailEntity.Cantidad);
                sale.Details.Add(detail);
            }
        }

        return sale;
    }

    /// <summary>
    /// Transforma un DetalleVentaEntity en un SaleDetail de dominio.
    /// </summary>
    public static SaleDetail ToDomain(this DetalleVentaEntity entity, Product product)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(product);

        return new SaleDetail(product, entity.Cantidad);
    }

    #endregion

    #region To Entity

    /// <summary>
    /// Transforma un objeto de dominio Sale en su representación de persistencia.
    /// </summary>
    public static VentaEntity ToEntity(this Sale domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        return new VentaEntity(domain.SaleId, domain.Folio)
        {
            FechaVenta = domain.SaleDate,
            Estado = (int)domain.Status,
            ClienteID = domain.Customer?.CustomerId
        };
    }

    /// <summary>
    /// Transforma la colección de detalles del dominio en entidades de persistencia.
    /// </summary>
    public static IEnumerable<DetalleVentaEntity> ToDetailEntities(this Sale domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        foreach (var detail in domain.Details)
        {
            yield return new DetalleVentaEntity(0, domain.SaleId, detail.Product.ProductId)
            {
                Cantidad = detail.Quantity,
                PrecioUnitario = detail.UnitPrice
            };
        }
    }

    #endregion
}
