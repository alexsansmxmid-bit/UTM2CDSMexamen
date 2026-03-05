using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Application.Interfaces;
using Application.UseCases;
using System.Reflection;
using Microsoft.Extensions.Configuration;

namespace API;

class Program
{
    static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddTransient<FoodCampusService>();

        // Requisito: Genéricos no vinculados (Unbound generics) usando nameof
        Console.WriteLine($"[DI] Iniciando escaneo de implementaciones para {nameof(IRepository<>)} utilizando Reflexión...");
        
        try
        {
            // Cargar capa Infrastructure dinámicamente para respetar restricciones
            var infraPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Infrastructure.dll");
            if (!File.Exists(infraPath))
            {
                PrintError($"No se encontró la librería de Infraestructura en: {infraPath}. Asegúrese de compilarla y copiarla al directorio de salida.");
                return;
            }

            var infraAssembly = Assembly.LoadFrom(infraPath);
            
            // Configurar DbContext usando reflexión
            var addDbContextMethod = infraAssembly.GetType("Infrastructure.Persistence.DependencyInjection")?.GetMethod("AddInfrastructureServices");
            if (addDbContextMethod != null)
            {
                addDbContextMethod.Invoke(null, new object[] { services, configuration });
            }
            else
            {
                var types = infraAssembly.GetTypes().Where(t => t.IsClass && !t.IsAbstract && t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition().Name == nameof(IRepository<>)));
                foreach (var type in types)
                {
                    var interfaceType = type.GetInterfaces().First(i => i.Name.EndsWith("Repository") && i.Name != nameof(IRepository<>));
                    services.AddTransient(interfaceType, type);
                    Console.WriteLine($"[DI] Registrado: {interfaceType.Name} -> {type.Name}");
                }
            }
        }
        catch (Exception ex)
        {
            File.WriteAllText("output_ex.txt", ex.ToString());
            PrintError($"Error crítico cargando Infraestructura. Log escrito en output_ex.txt.");
            return;
        }

        var serviceProvider = services.BuildServiceProvider();

        // Mostrar menú
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n--- FoodCampus Menu ---");
            Console.WriteLine("1. Registrar Restaurante");
            Console.WriteLine("2. Consultar Restaurantes");
            Console.WriteLine("3. Registrar Usuario");
            Console.WriteLine("4. Agregar Platillo a Restaurante");
            Console.WriteLine("5. Ver Menú de un Restaurante");
            Console.WriteLine("6. Registrar Pedido con Detalles");
            Console.WriteLine("7. Consultar Pedidos por Usuario");
            Console.WriteLine("8. Salir");
            Console.Write("Seleccione una opción: ");
            Console.ResetColor();

            var opcion = Console.ReadLine();
            
            try
            {
                var appService = serviceProvider.GetService<FoodCampusService>();
                if (appService == null) throw new InvalidOperationException("Servicio de aplicación no registrado.");

                switch (opcion)
                {
                    case "1":
                        await RegisterRestaurantSafe(appService);
                        break;
                    case "2":
                        await ViewRestaurantsSafe(appService);
                        break;
                    case "3":
                        await RegistrarUsuarioSafe(appService);
                        break;
                    case "4":
                        await RegistrarPlatilloSafe(appService);
                        break;
                    case "5":
                        await VerMenuSafe(appService);
                        break;
                    case "6":
                        await RegisterOrderSafe(appService);
                        break;
                    case "7":
                        await ViewOrdersSafe(appService);
                        break;
                    case "8":
                        return;
                    default:
                        PrintError("Opción inválida.");
                        break;
                }
            }
            catch (Exception ex)
            {
                PrintError($"Ocurrió un error inesperado: {ex.Message}");
            }
        }
    }

    static async Task RegisterRestaurantSafe(FoodCampusService svc)
    {
        try
        {
            Console.Write("Nombre: ");
            var nombre = Console.ReadLine() ?? string.Empty;
            
            Console.Write("Especialidad: ");
            var especialidad = Console.ReadLine();

            Console.Write("Horario Apertura (HH:mm): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out var apertura)) throw new FormatException("Formato de hora inválido.");

            Console.Write("Horario Cierre (HH:mm): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out var cierre)) throw new FormatException("Formato de hora inválido.");

            var id = await svc.RegistrarRestauranteAsync(nombre, especialidad, apertura, cierre);
            PrintSuccess($"Restaurante registrado con Id {id}.");
        }
        catch (Exception ex) { PrintError(ex.ToString()); }
    }

    static async Task ViewRestaurantsSafe(FoodCampusService svc)
    {
        try
        {
            var r = await svc.ListarRestaurantesAsync();
            foreach (var item in r) Console.WriteLine($"- [{item.Id}] {item.Nombre}");
        }
        catch (Exception ex) { PrintError(ex.ToString()); }
    }

    static async Task RegistrarUsuarioSafe(FoodCampusService svc)
    {
        try
        {
            Console.Write("Nombre del Usuario: ");
            var nombre = Console.ReadLine() ?? string.Empty;
            
            Console.Write("Direccion: ");
            var dir = Console.ReadLine() ?? string.Empty;

            var id = await svc.RegistrarUsuarioAsync(nombre, dir);
            PrintSuccess($"Usuario registrado con Id {id}.");
        }
        catch (Exception ex) { PrintError(ex.ToString()); }
    }

    static async Task RegistrarPlatilloSafe(FoodCampusService svc)
    {
        try
        {
            Console.Write("Id Restaurante: ");
            if (!int.TryParse(Console.ReadLine(), out var idRestaurante)) throw new FormatException("Id debe ser numérico.");

            Console.Write("Nombre Platillo: ");
            var nombre = Console.ReadLine() ?? string.Empty;

            Console.Write("Precio: ");
            if (!decimal.TryParse(Console.ReadLine(), out var precio)) throw new FormatException("Debe ser numérico.");

            var id = await svc.RegistrarPlatilloAsync(idRestaurante, nombre, precio);
            PrintSuccess($"Platillo agregado al restaurante {idRestaurante} con Id {id}.");
        }
        catch (Exception ex) { PrintError(ex.ToString()); }
    }

    static async Task VerMenuSafe(FoodCampusService svc)
    {
        try
        {
            Console.Write("Id Restaurante: ");
            if (!int.TryParse(Console.ReadLine(), out var idRestaurante)) throw new FormatException("Id debe ser numérico.");

            var platillos = await svc.ListarMenuRestauranteAsync(idRestaurante);
            Console.WriteLine($"\n--- Menú Restaurante {idRestaurante} ---");
            foreach (var p in platillos)
            {
                Console.WriteLine($"- [{p.Id}] {p.Nombre} - ${p.Precio:F2}");
            }
        }
        catch (Exception ex) { PrintError(ex.ToString()); }
    }

    static async Task RegisterOrderSafe(FoodCampusService svc)
    {
        try
        {
            Console.Write("Id Usuario: ");
            if (!int.TryParse(Console.ReadLine(), out var idUsuario)) throw new FormatException("Id debe ser numérico.");

            Console.Write("Costo de Envío: ");
            if (!decimal.TryParse(Console.ReadLine(), out var costoEnvio)) throw new FormatException("Costo debe ser numérico.");

            var details = new List<(int, int, decimal)>();
            while (true)
            {
                Console.Write("Agregar detalle? (s/n): ");
                if (Console.ReadLine()?.ToLower() != "s") break;

                Console.Write("Id Platillo: ");
                if (!int.TryParse(Console.ReadLine(), out var idPlatillo)) throw new FormatException("Debe ser numérico.");

                Console.Write("Cantidad: ");
                if (!int.TryParse(Console.ReadLine(), out var cant)) throw new FormatException("Debe ser numérico.");

                Console.Write("Subtotal: ");
                if (!decimal.TryParse(Console.ReadLine(), out var sub)) throw new FormatException("Debe ser numérico.");

                details.Add((idPlatillo, cant, sub));
            }

            var id = await svc.RegistrarPedidoAsync(idUsuario, costoEnvio, details);
            PrintSuccess($"Pedido maestro registrado con Id {id}.");
        }
        catch (Exception ex) { PrintError(ex.ToString()); }
    }

    static async Task ViewOrdersSafe(FoodCampusService svc)
    {
        try
        {
            Console.Write("Id Usuario: ");
            if (!int.TryParse(Console.ReadLine(), out var idUsuario)) throw new FormatException("Id debe ser numérico.");

            var orders = await svc.ListarPedidosPorUsuarioAsync(idUsuario);
            foreach (var o in orders) Console.WriteLine($"Pedido {o.IdPedido} - {o.FechaHora:g}");
        }
        catch (Exception ex) { PrintError(ex.ToString()); }
    }

    static void PrintError(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[Error]: {msg}");
        Console.ResetColor();
    }
    static void PrintSuccess(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[Éxito]: {msg}");
        Console.ResetColor();
    }
}
