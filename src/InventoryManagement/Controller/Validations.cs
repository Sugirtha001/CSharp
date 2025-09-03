namespace InventoryManagement.Controller
{
    /// <summary>
    /// It performs all the validations that include whether the product already exists or not.
    /// </summary>
    public static class Validations
    {
        /// <summary>
        /// Checks whether the users ID in valid or not and checks for duplicate ID's.
        /// </summary>
        /// <returns> True when ID is a valid one .False when ID in invalid and duplicate.</returns>
        /// <param name="productDetails"> passes the object.</param>
         public static bool IsProductEmpty(List<ProductDetails> productDetails)
         {
            if (productDetails.Count > 0)
            {
                return true;
            }
            else
            {
                Console.WriteLine("Your product list is empty.");
                return false;
            }
         }

        /// <summary>
        /// Checks whether the ID is Unique
        /// </summary>
        /// <param name="id">ID represents the products id.</param>
        /// <param name="productDetails">ID represents the product's ID .</param>
        /// <returns> True when ID is unique.</returns>
         public static bool IsValidID(string id, List<ProductDetails> productDetails)
         {
            var foundID = productDetails.Find(x => x.ProductId == id);
            if (foundID != null)
            {
                Console.WriteLine("Product ID already exists.");
                return false;
            }
            else
            {
                return true;
            }
         }

        /// <summary>
        /// Checks whether the price of the product entered is grater than 0..
        /// </summary>
        /// <param name="price">Represents the products price..</param>
        /// <returns> rue when product quantity is grater than 0.</returns>
         public static bool IsValidPrice(double price)
         {
            if (price <= 0)
            {
                Console.WriteLine("Price of the product must be grater than 0.");
                return false;
            }
            else
            {
                return true;
            }
         }

        /// <summary>
        /// Checks whether the Quantity of product entered is grater than 0.
        /// </summary>
        /// <param name="quantity">Represents the products quantity.</param>
        /// <returns> True when product quantity is grater than 0.</returns>
         public static bool IsValidQuantity(int quantity)
          {
            if (quantity <= 0)
            {
                Console.WriteLine("Quantity of the product must be greater than 0.");
                return false;
            }
            else
            {
                return true;
            }
         }
    }
}
