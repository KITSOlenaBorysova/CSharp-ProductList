class ProductList
{
    private List<Product> products = new List<Product>();

    public void AddProduct(Product product)
    {
        products.Add(product);
    }
    public void DisplayAllProducts()
    {
        foreach (var product in products)
        {
            DisplayProductDetails(product);
            Console.WriteLine("---------------------");
        }

        DisplayTotalCost(products);
    }

    public void SortProducts()
    {
        products = products.OrderBy(p => p.Price).ToList();
    }
    
    private void DisplayProductDetails(Product product)
    {
        Console.WriteLine($"Name: {product.Name}");
        Console.WriteLine($"Brand: {product.Category}");
        Console.WriteLine($"Price: {product.Price:C}");
    }

    public void DisplayTotalCost(List<Product> cart)
    {
        decimal totalCost = cart.Sum(p => p.Price);
        Console.WriteLine($"Total Cost: {totalCost:C}");
    }

    public void SearchProducts(string searchTerm)
    {
        Console.WriteLine("---------------------");
        Console.WriteLine("Searched items would be highlighted:");

        foreach (var p in products)
        {
            bool match = p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                        p.Category.Contains(searchTerm, StringComparison.OrdinalIgnoreCase);

            if (match)
            {
                Console.BackgroundColor = ConsoleColor.Yellow;
            }
            
            DisplayProductDetails(p);
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("---------------------");
        }
    }
}