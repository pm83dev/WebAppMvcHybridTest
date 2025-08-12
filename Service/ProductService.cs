public static class ProductService
{
    public static List<ProductData> GetProducts()
    {
        return InMemoryDb.GetProducts();
    }
}