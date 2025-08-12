public static class InMemoryDb
{
    private static List<ProductData> _products = new List<ProductData>
    {
        new ProductData { Name = "Product 1", Price = 10.0m, Description = "Description 1", Category = "Category 1" },
        new ProductData { Name = "Product 2", Price = 20.0m, Description = "Description 2", Category = "Category 2" },
        new ProductData { Name = "Product 3", Price = 30.0m, Description = "Description 3", Category = "Category 3" },
        new ProductData { Name = "Product 4", Price = 40.0m, Description = "Description 4", Category = "Category 4" },
        new ProductData { Name = "Product 5", Price = 50.0m, Description = "Description 5", Category = "Category 5" }
    };

    public static List<ProductData> GetProducts()
    {
        return _products;
    }

    public static void AddProduct(ProductData product)
    {
        _products.Add(product);
    }

    public static void RemoveProduct(ProductData product)
    {
        _products.Remove(product);
    }   
}