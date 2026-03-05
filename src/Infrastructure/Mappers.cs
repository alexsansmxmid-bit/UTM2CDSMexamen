using Domain;
using Infrastructure.DapperModels;

namespace Infrastructure.Mapping;

public static class PersistenceToDomainMapper
{
    public static Usuario ToDomain(this UsuarioModel m) => new()
    {
        Id = m.Id,
        Nombre = m.Nombre,
        Direccion = m.Direccion
    };

    public static Platillo ToDomain(this PlatilloModel m) => new()
    {
        Id = m.Id,
        RestauranteId = m.RestauranteId,
        Nombre = m.Nombre,
        Precio = m.Precio
    };
    public static Restaurante ToDomain(this RestauranteModel m) => new()
    {
        Id = m.Id,
        Nombre = m.Nombre,
        Especialidad = m.Especialidad,
        HorarioApertura = m.HorarioApertura,
        HorarioCierre = m.HorarioCierre,
        Menu = m.Menu?.Select(p => p.ToDomain()).ToList() ?? new()
    };

    public static Pedido ToDomain(this PedidoModel m) => new()
    {
        IdPedido = m.IdPedido,
        IdUsuario = m.IdUsuario,
        FechaHora = m.FechaHora,
        CostoEnvio = m.CostoEnvio
    };

    public static DetallePedido ToDomain(this DetallePedidoModel m) => new()
    {
        IdDetalle = m.IdDetalle,
        IdPedido = m.IdPedido,
        IdPlatillo = m.IdPlatillo,
        Cantidad = m.Cantidad,
        Subtotal = m.Subtotal
    };
}
