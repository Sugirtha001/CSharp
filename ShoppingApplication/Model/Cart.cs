namespace ShoppingApplication.Model
{
    /// <summary>
    /// Represents a product in the user's shopping cart.
    /// Stores the product name, chosen quantity, and price details.
    /// </summary>
    public class Cart
    {
        /// <summary>
        /// Gets or sets the name of the product that the user added to the cart.
        /// </summary>
        /// <value> The name of the product as a string.</value>
        public string? ProductName { get; set; }

        /// <summary>
        /// Gets or sets the quantity of the product selected by the user.
        /// </summary>
        /// <value> The quantity of the product as integer.</value>
        public int ProductQuantity { get; set; }

        /// <summary>
        /// Gets or sets the price of one unit of the product.
        /// </summary>
        /// <value> The price of one unit of the product as double.</value>
        public double ProductPrice { get; set; }
    }
}
