namespace ShoppingApplication.Model
{
    /// <summary>
    /// Represents the information about a product - including unique identifier, name, description, pricing, and quantity.
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Gets or sets the unique identifier for the product.
        /// </summary>
        /// <value> The unique identifier for the product as a string.</value>
        public string? Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the product.
        /// </summary>
        /// <value> The name of the product as a string.</value>
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets the detailed description of the product.
        /// </summary>
        /// <value> The description of the product as a string.</value>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the type or category of the product.
        /// </summary>
        /// <value> The category for the product as a string.</value>
        public string? Type { get; set; }

        /// <summary>
        /// Gets or sets the price of the product.
        /// </summary>
        /// <value> The price of the product as double.</value>
        public double Price { get; set; }

        /// <summary>
        /// Gets or sets the available quantity of the product in inventory.
        /// </summary>
        /// <value> The quantity of the product as integer.</value>
        public int Quantity { get; set; }
    }
}
