using Application.DTOs;
using Domain;

namespace Application.Mapping;

public static class DomainToDtoMapper
{
    public static UsuarioDto ToDto(this Usuario u) =>
        new(u.Id, u.Nombre, u.Direccion);

    public static PlatilloDto ToDto(this Platillo p) =>
        new(p.Id, p.Nombre, p.Precio);

    public static RestauranteDto ToDto(this Restaurante r) =>
        new(r.Id, r.Nombre, r.Especialidad, r.HorarioApertura, r.HorarioCierre, r.Menu?.Select(p => p.ToDto()).ToList() ?? new());

    public static PedidoDto ToDto(this Pedido p) =>
        new(p.IdPedido, p.IdUsuario, p.FechaHora, p.CostoEnvio, p.Detalles.Select(d => d.ToDto()).ToList());

    public static DetallePedidoDto ToDto(this DetallePedido d) =>
        new(d.IdPlatillo, d.Cantidad, d.Subtotal);
}
