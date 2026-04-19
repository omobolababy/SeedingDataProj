using SeedingDataProj.Services;

namespace SeedingDataProj.DisplayHandler;

public class ProductDisplay
{
      static ProductService _productService = new ProductService();

    public static void Display()
    {
        while (true)
        {
            Console.WriteLine("\n==== PRODUCT MENU ====");
            Console.WriteLine("1. View All");
            Console.WriteLine("2. Add Product");
            Console.WriteLine("3. Update Product");
            Console.WriteLine("4. Delete Product");
            Console.WriteLine("5. Exit");
            Console.Write("Select option: ");
            
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewAll();
                    break;
                case "2":
                    AddProduct();
                    break;
                case "3":
                    UpdateProduct();
                    break;
                case "4":
                    DeleteProduct();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
            
        }
    }

    private static void ViewAll()
    {
        var products = _productService.GetAll();
        
        Console.WriteLine("\n----Products----");
        foreach (var product in products)
        {
            Console.WriteLine($"{product.Id} - {product.Name} - {product.Price}");
        }
    }

    private static void AddProduct()
    {
        Console.Write("Enter product name: ");
        var name = Console.ReadLine();
        Console.Write("Enter product price: ");
        var price = decimal.Parse(Console.ReadLine());
        
        _productService.Add(price, name);
        Console.WriteLine("Product added successfully!");
    }
    
    private static void UpdateProduct()
    {
        Console.Write("Enter product ID: ");
        var id = int.Parse(Console.ReadLine());
        Console.Write("Enter new product name: ");
        var name = Console.ReadLine();
        Console.Write("Enter new product price: ");
        var price = decimal.Parse(Console.ReadLine());
        
        _productService.Update(id, name, price);
        Console.WriteLine("Product updated successfully!");
    }

    private static void DeleteProduct()
    {
        Console.Write("Enter product ID: ");
        var id = int.Parse(Console.ReadLine());
        
        _productService.Delete(id);
        Console.WriteLine("Product deleted successfully!");
    }
}