namespace Task2.Model
{
    /// <summary>
    /// Contains the supplier details - SupplierDetails ID, SupplierDetails Name , ProductDetails Id.
    /// </summary>
    public class SupplierDetails
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SupplierDetails"/> class.
        /// </summary>
        /// <param name="supplierID">It represents the supplier's Id as string.</param>
        /// <param name="supplierName">It represents the supplier's name as string.</param>
        /// <param name="productId">It represents the product id as double.</param>
        public SupplierDetails(string supplierID, string supplierName, string productId)
        {
            SupplierID = supplierID;
            SupplierName = supplierName;
            ProductId = productId;
        }

        /// <summary>
        /// Gets or Sets the Suppliers ID as string
        /// </summary>
        /// <value>It represents the supplier's Id as string.</value>
        public string SupplierID { get; set; }

        /// <summary>
        /// Gets or Sets the suppliers name or string
        /// </summary>
        /// <value>It represents the supplier's Name as string.</value>
        public string SupplierName { get; set; }

        /// <summary>
        /// Gets or Sets the product id as string.
        /// </summary>
        /// <value>It represents the product Id as string.</value>
        public string ProductId { get; set; }
    }
}
