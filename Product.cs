class Product
{
    public string Name;
    public string Category;
    public decimal Price;

    public Product(){}
    public Product(Product item)
    {
        Name = item.Name;
        Category = item.Category;
        Price = item.Price;
    }
}