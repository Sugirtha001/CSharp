using Task4.Model;

namespace Task4.Controller
{
    /// <summary>
    /// Contains the methods to add the product details to the list.
    /// </summary>
    public class AddProductDetails
    {
        /// <summary>
        /// This method adds the product to the list.
        /// </summary>
        /// <param name="products">Represents the list where the product details are stored</param>
        /// <returns>The updated product details with all added product informations.</returns>
        public static List<ProductDetails> AddProducts(List<ProductDetails> products)
        {
            products.Add(new ProductDetails("01", "Laptop", 400, "Electronics"));
            products.Add(new ProductDetails("02", "Ramayana", 500, "Books"));
            products.Add(new ProductDetails("03", "Phone", 500, "Electronics"));
            products.Add(new ProductDetails("04", "Maha Barath", 30, "Books"));
            products.Add(new ProductDetails("05", "AC", 80000, "Electronics"));
            products.Add(new ProductDetails("05", "Chair", 50000, "Furniture"));
            products.Add(new ProductDetails("06", "Laptop", 50000, "Electronics"));
            return products;
        }
    }
}
