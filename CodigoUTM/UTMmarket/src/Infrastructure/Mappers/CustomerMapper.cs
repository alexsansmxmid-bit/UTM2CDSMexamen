using UTMmarket.Core.Entities;
using UTMmarket.Infrastructure.Models.Data;

namespace UTMmarket.Infrastructure.Mappers;

/// <summary>
/// Proporciona métodos de extensión para el mapeo estático entre 
/// ClienteEntity (Infraestructura) y Customer (Dominio).
/// </summary>
public static class CustomerMapper
{
    /// <summary>
    /// Transforma una entidad de persistencia ClienteEntity en un objeto de dominio Customer.
    /// </summary>
    /// <param name="entity">La entidad de base de datos.</param>
    /// <returns>El objeto de dominio correspondiente.</returns>
    public static Customer ToDomain(this ClienteEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new Customer
        {
            CustomerId = entity.ClienteID,
            FullName = entity.NombreCompleto,
            Email = entity.Email,
            IsActive = entity.Activo
        };
    }

    /// <summary>
    /// Transforma un objeto de dominio Customer en una entidad de persistencia ClienteEntity.
    /// </summary>
    /// <param name="domain">El objeto de dominio.</param>
    /// <returns>La entidad de base de datos correspondiente.</returns>
    public static ClienteEntity ToEntity(this Customer domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        return new ClienteEntity(domain.CustomerId, domain.Email)
        {
            NombreCompleto = domain.FullName,
            Activo = domain.IsActive
        };
    }
}
