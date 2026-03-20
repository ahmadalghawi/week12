using System.Collections.Generic;
using System.Linq;

namespace ProductListApp;

public class ProductManager
{
    private readonly List<Product> _products = new();

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    [cite_start]// Sorts the list from low price to high [cite: 24]
    public IEnumerable<Product> GetSortedProducts()
    {
        return _products.OrderBy(p => p.Price);
    }

    [cite_start]// Summarizes the total price using LINQ [cite: 23, 27]
    public decimal GetTotalPrice()
    {
        return _products.Sum(p => p.Price);
    }

    [cite_start]// Searches for a product by name (case-insensitive) [cite: 32]
    public IEnumerable<Product> SearchProducts(string searchTerm)
    {
        return _products.Where(p => p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
    }

    public bool HasProducts => _products.Any();
}