using System;
using ProductListApp;

class Program
{
    static void Main()
    {
        ProductManager manager = new ProductManager();
        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();
            Console.WriteLine("To enter a new product follow the steps | To quit enter: \"Q\"");

            while (true)
            {
                Console.Write("Enter a Category: ");
                string? category = Console.ReadLine();
                if (category?.Trim().Equals("q", StringComparison.OrdinalIgnoreCase) == true) break;

                Console.Write("Enter a Product Name: ");
                string? name = Console.ReadLine();
                if (name?.Trim().Equals("q", StringComparison.OrdinalIgnoreCase) == true) break;

                Console.Write("Enter a Price: ");
                string? priceInput = Console.ReadLine();
                if (priceInput?.Trim().Equals("q", StringComparison.OrdinalIgnoreCase) == true) break;

                decimal price = 0;
                bool success = false;

                // Error Handling (Try-Catch-Finally) 
                try
                {
                    if (string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(name))
                    {
                        throw new Exception("Category and Name cannot be empty.");
                    }

                    price = decimal.Parse(priceInput!);

                    if (price < 0) throw new Exception("Price cannot be negative.");

                    success = true;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($">> Error: {ex.Message}");
                }
                finally
                {
                    Console.ResetColor();
                }

                if (success)
                {
                    manager.AddProduct(new Product { Category = category!, Name = name!, Price = price });
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("The product was successfully added!");
                    Console.ResetColor();
                    Console.WriteLine("-----------------------------------------");
                }
            }

            // Proudect List 
            if (manager.HasProducts)
            {
                DisplayProducts(manager, null);
            }

            // search and add list iten (Level 3 & 4)
            Console.WriteLine("\nTo enter a new product enter: \"P\" | To search for a product enter: \"S\" | To quit enter: \"Q\"");
            string? action = Console.ReadLine()?.Trim().ToLower();

            if (action == "q")
            {
                isRunning = false;
            }
            else if (action == "s")
            {
                Console.Write("Enter a Product Name to search: ");
                string? searchTerm = Console.ReadLine();

                // Search (Level 4)
                DisplayProducts(manager, searchTerm);

                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
            }
        }
    }

    static void DisplayProducts(ProductManager manager, string? highlightSearchTerm)
    {
        Console.WriteLine("\n-----------------------------------------");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"{"Category",-15} {"Product",-15} {"Price",-10}");
        Console.ResetColor();
        Console.WriteLine("-----------------------------------------");

        var sortedProducts = manager.GetSortedProducts();
        bool isSearching = false;

        foreach (var product in sortedProducts)
        {
            // Highlight the searched item
            bool shouldHighlight = !string.IsNullOrEmpty(highlightSearchTerm) &&
                                   product.Name.Contains(highlightSearchTerm, StringComparison.OrdinalIgnoreCase);
            

            if (shouldHighlight)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                isSearching = true;
            }
          
            

            Console.WriteLine($"{product.Category,-15} {product.Name,-15} {product.Price,-10}");
            Console.ResetColor();
        }

        Console.WriteLine("-----------------------------------------");
        Console.WriteLine($"Total amount: {manager.GetTotalPrice()}");
        Console.WriteLine(isSearching ? $"Showing results for: {highlightSearchTerm}" : $"the {highlightSearchTerm} not founded");



    }
}