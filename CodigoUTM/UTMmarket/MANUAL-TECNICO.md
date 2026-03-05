# Manual Técnico de Arquitectura: UTMmarket CLI

Este documento detalla la arquitectura de referencia, las dependencias y las guías de modernización para la aplicación de consola `UTMmarket`.

## 1. Resumen de Instalación de Dependencias

Se han instalado los siguientes paquetes NuGet para construir una base sólida, eficiente y compatible con Native AOT.

| Paquete                                       | Versión | Rol Arquitectónico                                                                                           |
| --------------------------------------------- | ------- | ------------------------------------------------------------------------------------------------------------ |
| `Microsoft.Data.SqlClient`                    | 6.1.4   | Driver oficial de SQL Server. Proporciona acceso a datos de bajo nivel y es fundamental para el rendimiento.   |
| `Dapper`                                      | 2.1.66  | Micro-ORM que mapea objetos con mínima sobrecarga. Su uso con AOT requiere generadores de código fuente.   |
| `Microsoft.Extensions.Hosting`                | 10.0.3  | Proporciona un host de aplicación genérico, inyección de dependencias, logging y gestión de configuración.  |
| `Microsoft.Extensions.Configuration.UserSecrets`| 10.0.3  | Habilita la carga de secretos de configuración desde el sistema de `user-secrets` durante el desarrollo.     |

## 2. Referencia de Implementación: `Program.cs`

El siguiente código establece un esqueleto funcional para la aplicación, utilizando el `HostApplicationBuilder` para una configuración simplificada y demostrando características de C# 14.

```csharp
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Data.SqlClient;
using System;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;

// Uso de HostApplicationBuilder para una configuración fluida y moderna
var builder = Host.CreateApplicationBuilder(args);

// 1. Configuración de Logging y Servicios
builder.Logging.AddConsole();
builder.Services.AddSingleton<App>();

// 2. Inyección de Dependencias para Acceso a Datos
// Se registra una fábrica para crear instancias de SqlConnection.
// Esto evita mantener una conexión abierta permanentemente y es AOT-friendly.
builder.Services.AddTransient<Func<SqlConnection>>(sp => () =>
{
    // NOTA: La cadena de conexión debe ser gestionada a través de user-secrets o variables de entorno.
    var connectionString = "Server=tcp:your_server.database.windows.net,1433;Initial Catalog=your_database;...";
    return new SqlConnection(connectionString);
});

var host = builder.Build();

// Punto de entrada de la aplicación
await host.Services.GetRequiredService<App>().RunAsync(CancellationToken.None);

/// <summary>
/// Clase principal de la aplicación que orquesta la lógica de negocio.
/// </summary>
public class App(ILogger<App> logger, Func<SqlConnection> dbConnectionFactory)
{
    // C# 14 'field' keyword: El compilador genera el campo de respaldo `_logger`.
    // Reduce el código boilerplate y mantiene la encapsulación.
    public ILogger<App> Logger { get; init; } = logger;
    
    private readonly Func<SqlConnection> _dbConnectionFactory = dbConnectionFactory;

    public async ValueTask RunAsync(CancellationToken cancellationToken)
    {
        Logger.LogInformation("Aplicación UTMmarket iniciada en modo AOT-ready.");

        await using var connection = _dbConnectionFactory();
        
        try
        {
            await connection.OpenAsync(cancellationToken);
            Logger.LogInformation("Conexión a la base de datos establecida con éxito.");
            
            // Aquí iría la lógica de negocio.
            // Ejemplo:
            // var products = await connection.QueryAsync<Product>("SELECT * FROM Products;");
            // Logger.LogInformation($"Encontrados {products.AsList().Count} productos.");

        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error durante la ejecución de la aplicación.");
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
            {
                await connection.CloseAsync();
                Logger.LogInformation("Conexión a la base de datos cerrada.");
            }
        }
    }
}
```

## 3. Notas de Modernización y Rendimiento

### Beneficios de los Constructores Primarios y la palabra clave `field` en C# 14

La combinación de constructores primarios (introducidos en C# 12) y la palabra clave `field` (mejorada en C# 14) simplifica drásticamente la declaración de clases.

- **Antes (C# < 12):**
  ```csharp
  public class App 
  {
      private readonly ILogger<App> _logger;
      private readonly Func<SqlConnection> _dbConnectionFactory;

      public App(ILogger<App> logger, Func<SqlConnection> dbConnectionFactory) 
      {
          _logger = logger;
          _dbConnectionFactory = dbConnectionFactory;
      }
      // ...
  }
  ```
- **Ahora (C# 12+):**
  ```csharp
  public class App(ILogger<App> logger, Func<SqlConnection> dbConnectionFactory)
  {
      // Los parámetros del constructor están disponibles en toda la clase.
      // ...
  }
  ```

Este enfoque reduce la verbosidad, elimina la necesidad de código boilerplate para la asignación de campos y mantiene el código limpio y fácil de leer.

### Optimización con Native AOT (Ahead-Of-Time)

Compilar en modo **Native AOT** ofrece ventajas cruciales para aplicaciones CLI y microservicios:

1.  **Arranque Casi Instantáneo:** El código se compila a binario nativo durante la publicación, eliminando la necesidad del compilador JIT (Just-In-Time) en tiempo de ejecución. Esto reduce drásticamente el tiempo de inicio.
2.  **Menor Consumo de Memoria:** Al no requerir el JIT, la huella de memoria de la aplicación es significativamente menor.
3.  **Paquete Auto-contenido:** El ejecutable final incluye el runtime de .NET y todas las dependencias necesarias, simplificando el despliegue en contenedores o sistemas sin .NET instalado.
4.  **Seguridad (Zero Trust):** Un binario más pequeño y pre-compilado reduce la superficie de ataque, ya que no hay código dinámico generándose en tiempo de ejecución.

**Importante:** Para que AOT funcione, el código debe ser "recortable" (trim-friendly) y evitar la reflexión en tiempo de ejecución. El uso de `HostApplicationBuilder` y generadores de fuentes (como los que `Dapper` podría necesitar para ser 100% compatible) es clave.

## 4. Guía de Ejecución y Compilación Nativa

Para compilar la aplicación como un binario nativo, sigue estos pasos:

1.  **Abre una terminal** en el directorio del proyecto `UTMmarket`.
2.  **Ejecuta el comando `dotnet publish`** con las flags para AOT:

    ```bash
    # Compila para la arquitectura del sistema operativo actual (Windows x64)
    dotnet publish -r win-x64 -c Release /p:PublishAot=true
    ```
    - `-r <RID>`: Especifica el Runtime Identifier (ej. `win-x64`, `linux-x64`, `osx-arm64`).
    - `-c Release`: Compila en modo Release para optimizaciones.
    - `/p:PublishAot=true`: Habilita la compilación Ahead-Of-Time.

3.  **Localiza el ejecutable** en el directorio `bin/Release/net10.0/win-x64/publish/`. Será un único archivo (`UTMmarket.exe` en Windows) que puedes ejecutar directamente.
