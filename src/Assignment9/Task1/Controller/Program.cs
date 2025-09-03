using ConsoleTables;
using Task1.View;

namespace Task1.Controller
{
    /// <summary>
    /// Gets the main entry point of the program.
    /// Contains the Main method.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Gets the main entry point of the program.
        /// </summary>
        public static void Main()
        {
            List<ProductDetails> products = new List<ProductDetails>();
            AddProductDetails.AddProducts(products);
            IEnumerable<ProductDetails> selectedProductInformationInDescendingOrder = products.Where(product => product.ProductCategory == "Electronics" && product.ProductPrice >= 500)
                                 .OrderByDescending(product => product.ProductPrice);
            ViewOutput.ViewElectronicsGreaterThan500(selectedProductInformationInDescendingOrder);
            double averageOfProductPrice = selectedProductInformationInDescendingOrder.Average(product => product.ProductPrice);
            Console.WriteLine($"average : " + averageOfProductPrice);
        }
    }
}