using System;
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

    // Requirement: Sorted from low price to high using LINQ
    public IEnumerable<Product> GetSortedProducts()
    {
        return _products.OrderBy(p => p.Price);
    }

    // Requirement: Summarize price at bottom using LINQ
    public decimal GetTotalPrice()
    {
        return _products.Sum(p => p.Price);
    }

    public bool HasProducts => _products.Any();
}