namespace InventoryManagement.Controller
{
    /// <summary>
    /// It contains the parameters of product details.
    /// </summary>
    public class ProductDetails
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProductDetails"/> class.
        /// </summary>
        /// <param name="productId">Stores the products ID.</param>
        /// <param name="productName">Stores the product  name.</param>
        /// <param name="productQuantity">Stores the quantity of products.</param>
        /// <param name="productPrice">Stores the price of the products.</param>
        public ProductDetails(string productId, string? productName, int productQuantity, double productPrice)
        {
            this.ProductId = productId;
            this.ProductName = productName;
            this.ProductQuantity = productQuantity;
            this.ProductPrice = productPrice;
        }

        /// <summary>
        /// Gets or Sets the Product ID.
        /// </summary>
        /// <value>
        /// Products ID is stored as a integer.</value>
        public string ProductId { get; set; }

        /// <summary>
        /// Gets or Sets the Product ID.
        /// </summary>
        /// <value>
        /// ProductName is stored as a string.</value>
        public string? ProductName { get; set; }

        /// <summary>
        /// Gets or Sets the total quantity Products.
        /// </summary>
        /// <value>
        /// The total quantity Products is stored as a integer.</value>
        public int ProductQuantity { get; set; }

        /// <summary>
        /// Gets or Sets the Product's price.
        /// </summary>
        /// <value>
        /// The Price of products are stored as a double.</value>
        public double ProductPrice { get; set; }
    }
}
