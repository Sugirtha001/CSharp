using ConsoleTables;
using Task4.Model;

namespace Task4.View
{
    /// <summary>
    /// Contains the method to display the details of book.
    /// </summary>
    public class ViewOutput
    {
        /// <summary>
        /// Represents the method to display the list of books and its details - Book id,Book name,Book price.
        /// </summary>
        /// <param name="findBooksAndSortThemByPrice">An list representing the product details about book.</param>
        public static void ViewDetailsOfBooks(IEnumerable<ProductDetails> findBooksAndSortThemByPrice)
        {
            ConsoleTable table = new ConsoleTable("Product ID", "Product Name ", "Product Category ", "Product Price");
            foreach (ProductDetails sortedProductDetails in findBooksAndSortThemByPrice)
            {
                table.AddRow(sortedProductDetails.ProductId, sortedProductDetails.ProductName, sortedProductDetails.ProductCategory, sortedProductDetails.ProductPrice);
            }

            table.Write();
        }
    }
}
