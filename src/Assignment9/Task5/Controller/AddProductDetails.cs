using Task5.Model;

namespace Task5.Controller
{
    /// <summary>
    /// Contains the methods to add the product details to the list.
    /// </summary>
    public class AddProductDetails
    {
        /// <summary>
        /// TAdds the product details to the list Product Details- product id, product name, product price,product category.
        /// </summary>
        /// <param name="products">Represents the list where the product details are stored</param>
        /// <returns>The updated product list with all the product information added.</returns>
        public static List<ProductDetails> AddProducts(List<ProductDetails> products)
        {
            products.Add(new ProductDetails("01", "Laptop", 400, "Electronics"));
            products.Add(new ProductDetails("02", "Table", 50000, "Furniture"));
            products.Add(new ProductDetails("03", "Phone", 500, "Electronics"));
            products.Add(new ProductDetails("04", "Table", 30, "Furniture"));
            products.Add(new ProductDetails("05", "AC", 80000, "Electronics"));
            products.Add(new ProductDetails("05", "Chair", 50000, "Furniture"));
            products.Add(new ProductDetails("06", "Laptop", 50000, "Electronics"));
            return products;
        }

        /// <summary>
        /// Adds the supplier details to the list supplier Details
        /// </summary>
        /// <param name="supplierDetails">Represents the list which contains the supplier information-Supplier Id , Supplier Name,Product ID.</param>
        /// <returns>The list with supplier information.</returns>
        public static List<SupplierDetails> AddSupplierDetails(List<SupplierDetails> supplierDetails)
        {
            supplierDetails.Add(new SupplierDetails("S021", "Abi", "02"));
            supplierDetails.Add(new SupplierDetails("S022", "Adam", "04"));
            supplierDetails.Add(new SupplierDetails("S023", "groot", "05"));
            supplierDetails.Add(new SupplierDetails("S024", "Zag", "06"));
            supplierDetails.Add(new SupplierDetails("S025", "sugi", "01"));
            supplierDetails.Add(new SupplierDetails("S026", "tom", "03"));
            return supplierDetails;
        }
    }
}
