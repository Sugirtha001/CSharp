namespace ShoppingApplication.Model
{
    /// <summary>
    /// Provides utility to load product data from the source.
    /// </summary>
    internal class Products
    {
        /// <summary>
        /// Gets or sets the list of products stored in the disc.
        /// </summary>
        /// <value>The list of products fetched from the JSON file.</value>
        public static List<Product> ProductsCatalog { get; set; } = new List<Product>();
    }
}