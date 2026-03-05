using UTMmarket.Core.Entities;
using UTMmarket.Infrastructure.Models.Data;

namespace UTMmarket.Infrastructure.Mappers;

/// <summary>
/// Proporciona métodos de extensión para el mapeo estático entre 
/// ProductoEntity (Infraestructura) y Product (Dominio).
/// </summary>
/// <remarks>
/// Implementado sin reflexión para garantizar compatibilidad total con Native AOT.
/// </remarks>
public static class ProductMapper
{
    /// <summary>
    /// Transforma una entidad de persistencia ProductoEntity en un objeto de dominio Product.
    /// </summary>
    /// <param name="entity">La entidad de base de datos.</param>
    /// <returns>El objeto de dominio correspondiente.</returns>
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new Product(entity.ProductoID, entity.Nombre, entity.SKU)
        {
            Brand = entity.Marca,
            Price = entity.Precio,
            Stock = entity.Stock
        };
    }

    /// <summary>
    /// Transforma un objeto de dominio Product en una entidad de persistencia ProductoEntity.
    /// </summary>
    /// <param name="domain">El objeto de dominio.</param>
    /// <returns>La entidad de base de datos correspondiente.</returns>
    public static ProductoEntity ToEntity(this Product domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        return new ProductoEntity(domain.ProductId, domain.Sku)
        {
            Nombre = domain.Name,
            Marca = domain.Brand,
            Precio = domain.Price,
            Stock = domain.Stock
        };
    }
}
