using ConsoleTables;

namespace Task1.View
{
    /// <summary>
    /// Contains the method to display Products of category Electronics and price greater than or equal to 500.
    /// </summary>
    public class ViewOutput
    {
        /// <summary>
        /// Represents the method to display the Products of category Electronics and price greater than or equal to 500 
        /// </summary>
        /// <param name="selectedProductInformationInDescendingOrder">An list representing the product details about book of Products of category Electronics and price greater than or equal to 500 .</param>
        public static void ViewElectronicsGreaterThan500(IEnumerable<ProductDetails> selectedProductInformationInDescendingOrder)
        {
            Console.WriteLine("Products of category Electronics and price greater than or equal to 500 : ");
            ConsoleTable table = new ConsoleTable("Product Name", "ProductDetails Price");
            foreach (var result in selectedProductInformationInDescendingOrder)
            {
                table.AddRow(result.ProductName, result.ProductPrice);
            }

            table.Write();
        }
    }
}
