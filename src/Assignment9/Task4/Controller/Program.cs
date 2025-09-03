using Task4.Model;
using Task4.View;

namespace Task4.Controller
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
            IEnumerable<ProductDetails> findBooksAndSortThemByPrice = products.Where(product => product.ProductCategory == "Books").OrderBy(product => product.ProductPrice);
            ViewOutput.ViewDetailsOfBooks(findBooksAndSortThemByPrice);
        }
    }
}