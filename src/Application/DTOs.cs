namespace Application.DTOs;

public record UsuarioDto(int Id, string Nombre, string Direccion);

public record PlatilloDto(int Id, string Nombre, decimal Precio);

public record RestauranteDto(int Id, string Nombre, string? Especialidad, TimeSpan HorarioApertura, TimeSpan HorarioCierre, List<PlatilloDto> Menu);

public record PedidoDto(int IdPedido, int IdUsuario, DateTime FechaHora, decimal CostoEnvio, List<DetallePedidoDto> Detalles);

public record DetallePedidoDto(int IdPlatillo, int Cantidad, decimal Subtotal);
