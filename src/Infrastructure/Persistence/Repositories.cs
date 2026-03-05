using Application.Interfaces;
using Domain;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Infrastructure.Mapping;
using Infrastructure.DapperModels;

namespace Infrastructure.Persistence;

public class RestauranteRepository : IRestauranteRepository
{
    private readonly FoodCampusContext _context;
    private readonly string _connectionString;

    public RestauranteRepository(FoodCampusContext context, IConfiguration configuration)
    {
        _context = context;
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
    }

    public async Task<IEnumerable<Restaurante>> GetAllAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = "SELECT * FROM Restaurante";
        var models = await connection.QueryAsync<RestauranteModel>(sql);
        return models.Select(m => m.ToDomain());
    }

    public async Task<Restaurante?> GetByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = "SELECT * FROM Restaurante WHERE Id = @Id";
        var m = await connection.QueryFirstOrDefaultAsync<RestauranteModel>(sql, new { Id = id });
        return m?.ToDomain();
    }

    public async Task<int> AddAsync(Restaurante restaurante)
    {
        _context.Restaurantes.Add(restaurante);
        await _context.SaveChangesAsync();
        return restaurante.Id;
    }
}

public class PedidoRepository : IPedidoRepository
{
    private readonly FoodCampusContext _context;

    public PedidoRepository(FoodCampusContext context)
    {
        _context = context;
    }

    public async Task<int> AddWithDetailsAsync(Pedido pedido)
    {
        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();
        return pedido.IdPedido;
    }

    public async Task<IEnumerable<Pedido>> GetByUsuarioIdAsync(int usuarioId)
    {
        return await _context.Pedidos
            .Include(p => p.Detalles)
            .AsNoTracking()
            .Where(p => p.IdUsuario == usuarioId)
            .ToListAsync();
    }
}

public class UsuarioRepository : IUsuarioRepository
{
    private readonly FoodCampusContext _context;
    private readonly string _connectionString;

    public UsuarioRepository(FoodCampusContext context, IConfiguration configuration)
    {
        _context = context;
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
    }

    public async Task<int> AddAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return usuario.Id;
    }

    public async Task<Usuario?> GetByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = "SELECT * FROM Usuario WHERE Id = @Id";
        var m = await connection.QueryFirstOrDefaultAsync<UsuarioModel>(sql, new { Id = id });
        return m?.ToDomain();
    }
}

public class PlatilloRepository : IPlatilloRepository
{
    private readonly FoodCampusContext _context;
    private readonly string _connectionString;

    public PlatilloRepository(FoodCampusContext context, IConfiguration configuration)
    {
        _context = context;
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
    }

    public async Task<int> AddAsync(Platillo platillo)
    {
        _context.Platillos.Add(platillo);
        await _context.SaveChangesAsync();
        return platillo.Id;
    }

    public async Task<IEnumerable<Platillo>> GetByRestauranteIdAsync(int restauranteId)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = "SELECT * FROM Platillo WHERE RestauranteId = @RestauranteId";
        var models = await connection.QueryAsync<PlatilloModel>(sql, new { RestauranteId = restauranteId });
        return models.Select(m => m.ToDomain());
    }
}
