using System.Globalization;
using UTMmarket.Core.Entities;

namespace UTMmarket.UI;

/// <summary>
/// Helper for console interactions and formatting.
/// </summary>
public static class ConsoleHelper
{
    public const string MenuArt = """
        ============================================================
           UTMmarket - Management System (v1.0.0-NET10)
        ============================================================
        """;

    public static void ShowMenu()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(MenuArt);
        Console.ResetColor();
        Console.WriteLine(" 1. List all products");
        Console.WriteLine(" 2. Find product by ID");
        Console.WriteLine(" 3. Register new product");
        Console.WriteLine(" 4. Register new customer");
        Console.WriteLine(" 5. List all customers");
        Console.WriteLine(" 6. Register new sale");
        Console.WriteLine(" 7. Consult sales by date");
        Console.WriteLine(" 8. View movement history");
        Console.WriteLine(" 9. Exit");
        Console.Write("\nSelect an option: ");
    }

    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";
            if (DateTime.TryParse(input, CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime result))
            {
                return result;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[Error] Please enter a valid date (e.g., YYYY-MM-DD).");
            Console.ResetColor();
        }
    }

    public static int ReadInt(string prompt, int min = 0)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int result) && result >= min)
            {
                return result;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Error] Please enter a valid integer (min: {min}).");
            Console.ResetColor();
        }
    }

    public static decimal ReadDecimal(string prompt, decimal min = 0)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";
            if (decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result) && result >= min)
            {
                return result;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Error] Please enter a valid price (min: {min}).");
            Console.ResetColor();
        }
    }

    public static string ReadString(string prompt, bool required = true)
    {
        while (true)
        {
            Console.Write(prompt);
            string result = Console.ReadLine()?.Trim() ?? "";
            if (!required || !string.IsNullOrWhiteSpace(result))
            {
                return result;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[Error] This field is required.");
            Console.ResetColor();
        }
    }

    public static void PrintHeader(string title)
    {
        Console.WriteLine($"\n--- {title.ToUpper()} ---");
    }

    public static void PrintProduct(Product p)
    {
        Console.WriteLine($"[{p.ProductId}] {p.Name} | SKU: {p.Sku} | Brand: {p.Brand ?? "N/A"} | Price: {p.Price:C} | Stock: {p.Stock}");
    }
}
