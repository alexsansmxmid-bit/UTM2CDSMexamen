using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UTMmarket.Core.Entities;
using UTMmarket.Core.UseCases;
using UTMmarket.UI;

var builder = Host.CreateApplicationBuilder(args);

// Ensure user secrets are loaded in development (done automatically by CreateApplicationBuilder 
// when DOTNET_ENVIRONMENT=Development is set in launchSettings.json)

// Register layers
builder.Services.AddPersistenceInfrastructure(builder.Configuration);
builder.Services.AddApplicationUseCases();

using IHost host = builder.Build();

bool exit = false;

while (!exit)
{
    Console.Clear();
    ConsoleHelper.ShowMenu();
    
    string choice = Console.ReadLine() ?? "";
    
    using (var scope = host.Services.CreateScope())
    {
        try 
        {
            switch (choice)
            {
                case "1":
                    await ListAllProductsAsync(scope.ServiceProvider);
                    break;
                case "2":
                    await FindProductByIdAsync(scope.ServiceProvider);
                    break;
                case "3":
                    await RegisterProductAsync(scope.ServiceProvider);
                    break;
                case "4":
                    await RegisterCustomerAsync(scope.ServiceProvider);
                    break;
                case "5":
                    await ListAllCustomersAsync(scope.ServiceProvider);
                    break;
                case "6":
                    await RegisterSaleAsync(scope.ServiceProvider);
                    break;
                case "7":
                    await ConsultSalesByDateAsync(scope.ServiceProvider);
                    break;
                case "8":
                    await ViewMovementHistoryAsync(scope.ServiceProvider);
                    break;
                case "9":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option. Press any key to continue...");
                    Console.ReadKey();
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[Critical Error] {ex.Message}");
            Console.ResetColor();
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
        }
    }
}

Console.WriteLine("\nThank you for using UTMmarket. Goodbye!");

#region Menu Actions

async Task ListAllProductsAsync(IServiceProvider sp)
{
    ConsoleHelper.PrintHeader("Product Inventory");
    var useCase = sp.GetRequiredService<IGetAllProductsUseCase>();
    
    int count = 0;
    await foreach (var product in useCase.ExecuteAsync())
    {
        ConsoleHelper.PrintProduct(product);
        count++;
    }
    
    if (count == 0) Console.WriteLine("No products found.");
    Console.WriteLine("\nPress any key to return...");
    Console.ReadKey();
}

async Task FindProductByIdAsync(IServiceProvider sp)
{
    ConsoleHelper.PrintHeader("Find Product");
    int id = ConsoleHelper.ReadInt("Enter Product ID: ");
    
    var useCase = sp.GetRequiredService<IGetProductByIdUseCase>();
    var product = await useCase.ExecuteAsync(id);
    
    if (product != null)
    {
        ConsoleHelper.PrintProduct(product);
    }
    else
    {
        Console.WriteLine($"Product with ID {id} not found.");
    }
    
    Console.WriteLine("\nPress any key to return...");
    Console.ReadKey();
}

async Task RegisterProductAsync(IServiceProvider sp)
{
    ConsoleHelper.PrintHeader("Register New Product");
    
    string sku = ConsoleHelper.ReadString("SKU: ");
    string name = ConsoleHelper.ReadString("Name: ");
    string? brand = ConsoleHelper.ReadString("Brand (optional): ", false);
    decimal price = ConsoleHelper.ReadDecimal("Price: ");
    int stock = ConsoleHelper.ReadInt("Initial Stock: ");
    
    var product = new Product(0, name, sku)
    {
        Brand = string.IsNullOrWhiteSpace(brand) ? null : brand,
        Price = price,
        Stock = stock
    };
    
    var useCase = sp.GetRequiredService<ICreateProductUseCase>();
    await useCase.ExecuteAsync(product);
    
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\n[Success] Product registered successfully.");
    Console.ResetColor();
    Console.WriteLine("Press any key to return...");
    Console.ReadKey();
}

async Task ConsultSalesByDateAsync(IServiceProvider sp)
{
    ConsoleHelper.PrintHeader("Consult Sales by Date Range");
    
    DateTime startDate = ConsoleHelper.ReadDate("Enter Start Date (YYYY-MM-DD): ");
    DateTime endDate = ConsoleHelper.ReadDate("Enter End Date (YYYY-MM-DD): ");
    
    var useCase = sp.GetRequiredService<IFetchSalesByFilterUseCase>();
    var filter = new SaleFilter(StartDate: startDate, EndDate: endDate);
    
    Console.WriteLine("\n" + new string('-', 60));
    Console.WriteLine($"{"Folio",-15} | {"Date",-20} | {"Total Amount",-15}");
    Console.WriteLine(new string('-', 60));
    
    int count = 0;
    decimal totalPeriod = 0;
    
    await foreach (var sale in useCase.ExecuteAsync(filter))
    {
        Console.WriteLine($"{sale.Folio,-15} | {sale.SaleDate.ToString("yyyy-MM-dd HH:mm"),-20} | {sale.TotalSale,15:C}");
        count++;
        totalPeriod += sale.TotalSale;
    }
    
    Console.WriteLine(new string('-', 60));
    
    if (count == 0)
    {
        Console.WriteLine("No sales found in the specified range.");
    }
    else
    {
        Console.WriteLine($"Total Transactions: {count} | Total Amount: {totalPeriod:C}");
    }
    
    Console.WriteLine("\nPress any key to return...");
    Console.ReadKey();
}

async Task RegisterCustomerAsync(IServiceProvider sp)
{
    ConsoleHelper.PrintHeader("Register New Customer");
    
    string name = ConsoleHelper.ReadString("Full Name: ");
    string email = ConsoleHelper.ReadString("Email: ");
    
    var customer = new Customer
    {
        FullName = name,
        Email = email
    };
    
    var useCase = sp.GetRequiredService<ICreateCustomerUseCase>();
    await useCase.ExecuteAsync(customer);
    
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\n[Success] Customer registered successfully.");
    Console.ResetColor();
    Console.WriteLine("Press any key to return...");
    Console.ReadKey();
}

async Task ListAllCustomersAsync(IServiceProvider sp)
{
    ConsoleHelper.PrintHeader("Customer Directory");
    var useCase = sp.GetRequiredService<IFetchAllCustomersUseCase>();
    
    int count = 0;
    await foreach (var customer in useCase.ExecuteAsync())
    {
        Console.WriteLine($"[{customer.CustomerId}] {customer.FullName} | {customer.Email} | Active: {customer.IsActive}");
        count++;
    }
    
    if (count == 0) Console.WriteLine("No customers found.");
    Console.WriteLine("\nPress any key to return...");
    Console.ReadKey();
}

async Task RegisterSaleAsync(IServiceProvider sp)
{
    ConsoleHelper.PrintHeader("Register New Sale");
    
    // 1. Opcionalmente seleccionar cliente
    Console.WriteLine("Do you want to associate a customer? (y/n)");
    Customer? selectedCustomer = null;
    if (Console.ReadLine()?.ToLower() == "y")
    {
        int customerId = ConsoleHelper.ReadInt("Enter Customer ID: ");
        var customerRepo = sp.GetRequiredService<UTMmarket.Core.Repositories.ICustomerRepository>();
        selectedCustomer = await customerRepo.GetByIdAsync(customerId);
        if (selectedCustomer == null)
        {
            Console.WriteLine("Customer not found. Proceeding without customer.");
        }
    }

    var sale = new Sale(0, $"V-{DateTime.Now:yyyyMMddHHmmss}")
    {
        Customer = selectedCustomer
    };

    // 2. Agregar productos
    bool addingProducts = true;
    var productRepo = sp.GetRequiredService<UTMmarket.Core.Repositories.IProductRepository>();

    while (addingProducts)
    {
        int productId = ConsoleHelper.ReadInt("Enter Product ID to add: ");
        var product = await productRepo.GetByIdAsync(productId);
        
        if (product == null)
        {
            Console.WriteLine("Product not found.");
        }
        else
        {
            int quantity = ConsoleHelper.ReadInt($"Quantity for {product.Name} (Stock: {product.Stock}): ", 1);
            if (quantity > product.Stock)
            {
                Console.WriteLine("Insufficient stock.");
            }
            else
            {
                sale.Details.Add(new SaleDetail(product, quantity));
                Console.WriteLine("Product added.");
            }
        }

        Console.WriteLine("Add another product? (y/n)");
        addingProducts = Console.ReadLine()?.ToLower() == "y";
    }

    if (sale.Details.Count == 0)
    {
        Console.WriteLine("Sale cancelled: No products added.");
    }
    else
    {
        Console.WriteLine($"\nTotal Sale: {sale.TotalSale:C}");
        Console.WriteLine("Confirm sale? (y/n)");
        if (Console.ReadLine()?.ToLower() == "y")
        {
            var createSaleUseCase = sp.GetRequiredService<ICreateSaleUseCase>();
            await createSaleUseCase.ExecuteAsync(sale);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[Success] Sale {sale.Folio} registered successfully.");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("Sale cancelled.");
        }
    }

    Console.WriteLine("\nPress any key to return...");
    Console.ReadKey();
}

async Task ViewMovementHistoryAsync(IServiceProvider sp)
{
    ConsoleHelper.PrintHeader("Inventory Movement History");
    var useCase = sp.GetRequiredService<IFetchStockMovementsUseCase>();
    
    Console.WriteLine("\n" + new string('-', 80));
    Console.WriteLine($"{"Date",-20} | {"Type",-10} | {"Product",-20} | {"Qty",-5} | {"Ref",-15}");
    Console.WriteLine(new string('-', 80));
    
    int count = 0;
    await foreach (var movement in useCase.ExecuteAsync())
    {
        string typeStr = movement.Type == MovementType.Income ? "INCOME" : "OUTCOME";
        Console.WriteLine($"{movement.Date.ToString("yyyy-MM-dd HH:mm"),-20} | {typeStr,-10} | {movement.Product.Name,-20} | {movement.Quantity,-5} | {movement.Reference,-15}");
        count++;
    }
    
    Console.WriteLine(new string('-', 80));
    if (count == 0) Console.WriteLine("No movements recorded.");
    
    Console.WriteLine("\nPress any key to return...");
    Console.ReadKey();
}

#endregion
