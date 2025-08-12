public static class ProductService
{
    public static List<ProductData> GetProducts()
    {
        return InMemoryDb.GetProducts();
    }

    public static void AddProduct(ProductData product)
    {
        InMemoryDb.AddProduct(product);
    }

    public static void RemoveProduct(ProductData product)
    {
        InMemoryDb.RemoveProduct(product);
    }
}