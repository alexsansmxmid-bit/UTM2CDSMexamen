using Domain;

namespace Application.Interfaces;

public interface IRepository<T> where T : class
{
    // Marker interface para Unbound Generics en DI
}

public interface IRestauranteRepository : IRepository<Restaurante>
{
    Task<IEnumerable<Restaurante>> GetAllAsync();
    Task<Restaurante?> GetByIdAsync(int id);
    Task<int> AddAsync(Restaurante restaurante);
}

public interface IPedidoRepository : IRepository<Pedido>
{
    Task<IEnumerable<Pedido>> GetByUsuarioIdAsync(int usuarioId);
    Task<int> AddWithDetailsAsync(Pedido pedido);
}

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> GetByIdAsync(int id);
    Task<int> AddAsync(Usuario usuario);
}

public interface IPlatilloRepository : IRepository<Platillo>
{
    Task<IEnumerable<Platillo>> GetByRestauranteIdAsync(int restauranteId);
    Task<int> AddAsync(Platillo platillo);
}
