namespace Task4.Model
{
    /// <summary>
    /// Contains all the ProductDetails details- Product id, product name , product price, product price.
    /// </summary>
    public class ProductDetails
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProductDetails"/> class.
        /// </summary>
        /// <param name="productId">Stores the products ID.</param>
        /// <param name="productName">Stores the product name.</param>
        /// <param name="productPrice">Stores the price of the products.</param>
        /// <param name="productCategory">Stores the quantity of products.</param>
        public ProductDetails(string productId, string productName, double productPrice, string productCategory)
        {
            this.ProductCategory = productCategory;
            this.ProductName = productName;
            this.ProductId = productId;
            this.ProductPrice = productPrice;
        }

        /// <summary>
        /// Gets or Sets the ProductDetails ID.
        /// </summary>
        /// <value>
        /// Product Name's are stored as a string.</value>
        public string ProductName { get; set; }

        /// <summary>
        /// Gets or Sets the ProductDetails ID.
        /// </summary>
        /// <value>
        /// Products ID's are stored as a integer.</value>
        public string ProductId { get; set; }

        /// <summary>
        /// Gets or Sets the ProductDetails's price.
        /// </summary>
        /// <value>
        /// The Price of products are stored as a double.</value>
        public double ProductPrice { get; set; }

        /// <summary>
        /// Gets or Sets the category of products.
        /// </summary>
        /// <value>
        /// The category of products are stored as a integer.</value>
        public string ProductCategory { get; set; }
    }
}
