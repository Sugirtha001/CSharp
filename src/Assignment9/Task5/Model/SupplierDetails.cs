namespace Task5.Model
{
    /// <summary>
    /// Contains the supplier details - Supplier ID, Supplier Name , Product Id.
    /// </summary>
    public class SupplierDetails
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SupplierDetails"/> class.
        /// </summary>
        /// <param name="supplierID">Represents the supplier's Id as string.</param>
        /// <param name="supplierName">Represents the supplier's name as string.</param>
        /// <param name="productId">Represents the product id as double.</param>
        public SupplierDetails(string supplierID, string supplierName, string productId)
        {
            this.SupplierID = supplierID;
            this.SupplierName = supplierName;
            this.ProductId = productId;
        }

        /// <summary>
        /// Gets or Sets the Suppliers ID as string
        /// </summary>
        /// <value>Supplier's Id as string.</value>
        public string SupplierID { get; set; }

        /// <summary>
        /// Gets or Sets the suppliers name or string
        /// </summary>
        /// <value>Supplier's Name as string.</value>
        public string SupplierName { get; set; }

        /// <summary>
        /// Gets or Sets the product id as string.
        /// </summary>
        /// <value>Product Id as string.</value>
        public string ProductId { get; set; }
    }
}
