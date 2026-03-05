using Application.DTOs;
using Application.Interfaces;
using Application.Mapping;
using Domain;

namespace Application.UseCases;

public class FoodCampusService
{
    private readonly IRestauranteRepository _restauranteRepo;
    private readonly IPedidoRepository _pedidoRepo;
    private readonly IUsuarioRepository _usuarioRepo;
    private readonly IPlatilloRepository _platilloRepo;

    public FoodCampusService(
        IRestauranteRepository restauranteRepo, 
        IPedidoRepository pedidoRepo,
        IUsuarioRepository usuarioRepo,
        IPlatilloRepository platilloRepo)
    {
        _restauranteRepo = restauranteRepo;
        _pedidoRepo = pedidoRepo;
        _usuarioRepo = usuarioRepo;
        _platilloRepo = platilloRepo;
    }

    public async Task<IEnumerable<RestauranteDto>> ListarRestaurantesAsync()
    {
        var restaurantes = await _restauranteRepo.GetAllAsync();
        return restaurantes.Select(r => r.ToDto());
    }

    public async Task<int> RegistrarRestauranteAsync(string nombre, string? especialidad, TimeSpan apertura, TimeSpan cierre)
    {
        var restaurante = new Restaurante
        {
            Nombre = nombre,
            Especialidad = especialidad,
            HorarioApertura = apertura,
            HorarioCierre = cierre
        };
        return await _restauranteRepo.AddAsync(restaurante);
    }

    public async Task<int> RegistrarPedidoAsync(int usuarioId, decimal costoEnvio, List<(int IdPlatillo, int Cantidad, decimal Subtotal)> detalles)
    {
        var pedido = new Pedido
        {
            IdUsuario = usuarioId,
            CostoEnvio = costoEnvio
        };

        foreach (var det in detalles)
        {
            var detalle = new DetallePedido
            {
                IdPlatillo = det.IdPlatillo,
                Cantidad = det.Cantidad,
                Subtotal = det.Subtotal
            };
            pedido.Detalles.Add(detalle);
        }

        return await _pedidoRepo.AddWithDetailsAsync(pedido);
    }

    public async Task<IEnumerable<PedidoDto>> ListarPedidosPorUsuarioAsync(int usuarioId)
    {
        var pedidos = await _pedidoRepo.GetByUsuarioIdAsync(usuarioId);
        return pedidos.Select(p => p.ToDto());
    }

    public async Task<int> RegistrarUsuarioAsync(string nombre, string direccion)
    {
        var usuario = new Usuario
        {
            Nombre = nombre,
            Direccion = direccion
        };
        return await _usuarioRepo.AddAsync(usuario);
    }

    public async Task<int> RegistrarPlatilloAsync(int restauranteId, string nombre, decimal precio)
    {
        // Verificar si el restaurante existe (opcional, pero buena práctica)
        var rest = await _restauranteRepo.GetByIdAsync(restauranteId);
        if (rest == null) throw new ArgumentException("El restaurante no existe.");

        var platillo = new Platillo
        {
            RestauranteId = restauranteId,
            Nombre = nombre,
            Precio = precio
        };
        return await _platilloRepo.AddAsync(platillo);
    }

    public async Task<IEnumerable<PlatilloDto>> ListarMenuRestauranteAsync(int restauranteId)
    {
        var platillos = await _platilloRepo.GetByRestauranteIdAsync(restauranteId);
        return platillos.Select(p => p.ToDto());
    }
}
