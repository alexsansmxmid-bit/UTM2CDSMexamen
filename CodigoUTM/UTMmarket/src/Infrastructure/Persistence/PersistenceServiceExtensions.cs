using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UTMmarket.Core.Repositories;
using UTMmarket.Infrastructure.Persistence;
using UTMmarket.Infrastructure.Repositories;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Proporciona métodos de extensión para el registro de servicios de infraestructura de datos.
/// </summary>
public static class PersistenceServiceExtensions
{
    /// <summary>
    /// Registra la infraestructura de persistencia segura en el contenedor de servicios.
    /// </summary>
    /// <param name="services">Contenedor de servicios.</param>
    /// <param name="configuration">Acceso a la configuración del sistema.</param>
    /// <returns>El contenedor de servicios para encadenamiento.</returns>
    public static IServiceCollection AddPersistenceInfrastructure(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new InvalidOperationException("Cadena de conexión 'DefaultConnection' no encontrada.");

        services.AddSingleton<IDbConnectionFactory>(_ => new SqlConnectionFactory 
        { 
            ConnectionString = connectionString 
        });

        // Registro de repositorios
        services.AddScoped<IProductRepository, ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository, SaleRepositoryImpl>();
        services.AddScoped<ICustomerRepository, CustomerRepositoryImpl>();
        services.AddScoped<IStockMovementRepository, StockMovementRepositoryImpl>();

        return services;
        }
        }
