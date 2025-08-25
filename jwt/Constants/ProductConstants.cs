using jwt.Models;


namespace jwt.Constants
{
    public class ProductConstants
    {
        public static List<ProductsModel> Products = new List<ProductsModel>()
        {
            new ProductsModel() { Name = "Laptop",   Description = "High-performance laptop" },
            new ProductsModel() { Name = "Smartphone",   Description = "Latest model smartphone" },
            new ProductsModel() { Name = "Headphones",   Description = "Noise-cancelling headphones" }
        };
    }
}
