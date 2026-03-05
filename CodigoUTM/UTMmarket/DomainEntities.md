# Manual Técnico: Capa de Entidades de Dominio

Este documento describe el diseño y la implementación de la capa de entidades de dominio para el proyecto `UTMmarket`, siguiendo los principios de Domain-Driven Design (DDD) y las capacidades de C# 14 para código limpio y optimizado para Native AOT.

## 1. Estructura de Archivos

Las entidades se han organizado bajo el directorio `src/Core/Entities/`, manteniendo el núcleo del negocio aislado de las capas de infraestructura.

```
/src
└── /Core
    └── /Entities
        ├── Product.cs
        ├── Sale.cs
        ├── SaleDetail.cs
        └── SaleStatus.cs
```

## 2. Definición del 'Enum' de Estatus de Venta (`SaleStatus.cs`)

Se define una enumeración para controlar los estados válidos de una venta, mejorando la legibilidad y evitando el uso de "magic strings".

```csharp
namespace UTMmarket.Core.Entities;

/// <summary>
/// Define los posibles estados de una venta.
/// </summary>
public enum SaleStatus
{
    Pending,
    Completed,
    Cancelled
}
```

## 3. Código Fuente de las Entidades de Dominio

A continuación se presenta el código completo de cada entidad, diseñado para ser un POCO (Plain Old CLR Object) puro, sin dependencias externas.

### `Product.cs`

La entidad `Product` utiliza un constructor primario para sus identificadores y la palabra clave `field` para encapsular la lógica de validación directamente en los `setters` de las propiedades, asegurando que el estado del objeto siempre sea válido.

```csharp
namespace UTMmarket.Core.Entities;

/// <summary>
/// Representa un producto en el dominio de negocio.
/// </summary>
public class Product(int productId, string name, string sku)
{
    public int ProductId { get; init; } = productId;
    public string Name { get; set; } = name;
    public string Sku { get; set; } = sku;
    public string? Brand { get; set; }

    public decimal Price
    {
        get => field;
        set
        {
            if (value < 0) 
                throw new ArgumentException("El precio no puede ser negativo.");
            field = value;
        }
    }

    public int Stock
    {
        get => field;
        set
        {
            if (value < 0)
                throw new ArgumentException("El stock no puede ser negativo.");
            field = value;
        }
    }
}
```

### `SaleDetail.cs`

Este objeto de valor captura el estado de un producto en un punto específico del tiempo (el momento de la venta), garantizando la integridad de los registros históricos. El precio (`UnitPrice`) se congela en el momento de la creación.

```csharp
namespace UTMmarket.Core.Entities;

/// <summary>
/// Representa una línea de detalle en una venta.
/// </summary>
public class SaleDetail(Product product, int quantity)
{
    public Product Product { get; init; } = product;
    public decimal UnitPrice { get; init; } = product.Price; // Captura de precio histórico
    public int Quantity { get; set; } = quantity;

    /// <summary>
    /// Propiedad calculada con cuerpo de expresión.
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;
}
```

### `Sale.cs`

Como raíz del agregado, `Sale` orquesta los detalles y proporciona una vista consolidada del estado de la transacción. Las propiedades calculadas (`TotalItems`, `TotalSale`) usan cuerpos de expresión para agregar los datos de la colección de detalles de forma concisa.

```csharp
using System.Collections.ObjectModel;

namespace UTMmarket.Core.Entities;

/// <summary>
/// Representa el agregado de una Venta.
/// </summary>
public class Sale(int saleId, string folio)
{
    public int SaleId { get; init; } = saleId;
    public string Folio { get; set; } = folio;
    public DateTime SaleDate { get; init; } = DateTime.Now;
    public SaleStatus Status { get; set; } = SaleStatus.Pending;
    public Collection<SaleDetail> Details { get; set; } = new();

    /// <summary>
    /// Propiedad calculada para el total de ítems.
    /// </summary>
    public int TotalItems => Details.Sum(d => d.Quantity);

    /// <summary>
    /// Propiedad calculada para el monto total de la venta.
    /// </summary>
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);
}
```

## 4. Reducción de Boilerplate con la palabra clave `field`

La palabra clave `field` de C# 14 es una mejora sintáctica significativa para implementar la lógica de validación en propiedades auto-implementadas.

- **Problema Clásico (Sin `field`):** Para añadir lógica a un `setter`, era necesario declarar un campo privado explícito, lo que resultaba en código repetitivo y verboso.

  ```csharp
  private decimal _price; // Campo de respaldo manual
  public decimal Price
  {
      get { return _price; }
      set 
      {
          if (value < 0) throw new ArgumentException(...);
          _price = value; 
      }
  }
  ```

- **Solución Moderna (Con `field`):** La palabra clave `field` actúa como un alias para el campo de respaldo generado automáticamente por el compilador. Esto nos permite acceder a él dentro del `getter` o `setter` sin tener que declararlo.

  ```csharp
  public decimal Price
  {
      get => field; // 'field' se refiere al backing field
      set
      {
          if (value < 0) throw new ArgumentException(...);
          field = value; // Se asigna al backing field
      }
  }
  ```

**Ventaja:** Se obtiene la concisión de una propiedad auto-implementada con la flexibilidad de un campo de respaldo explícito, resultando en un código de dominio más limpio, más fácil de mantener y con las reglas de negocio claramente encapsuladas.
