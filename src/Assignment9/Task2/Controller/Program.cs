using ConsoleTables;
using Task2.Model;

namespace Task2.Controller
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
            List<SupplierDetails> supplier = new List<SupplierDetails>();
            AddProductDetails.AddSupplierDetails(supplier);
            var result = products.GroupBy(product => product.ProductCategory)
                                  .Select(i => new
                                  {
                                      Category=i.Key,
                                      Count = i.Count(),
                                  });
            ConsoleTable table = new ConsoleTable("ProductDetails Category", "ProductDetails Count");
            foreach (var group in result)
            {
                table.AddRow(group.Category, group.Count);
            }

            table.Write();
            var joinedList = products.Join(supplier, product => product.ProductId, suplier => suplier.ProductId, (product, suplier) => new
            {
                product.ProductId,
                suplier.SupplierName,
                product.ProductName,
                product.ProductCategory,
            }).ToList();

            ConsoleTable table1 = new ConsoleTable("ProductDetails Id", "ProductName", "ProductDetails Category", "SupplierDetails Name");
            foreach (var group in joinedList)
            {
                table1.AddRow(group.ProductId, group.ProductName, group.ProductCategory, group.SupplierName);
            }

            table1.Write();
        }
    }
}