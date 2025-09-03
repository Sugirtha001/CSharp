using Task5.Model;

namespace Task5.Controller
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
            var queryBuilder = new QueryBuilder<ProductDetails, SupplierDetails>(products, supplier);
            var result = queryBuilder.Filter(p => p.ProductPrice > 500).SortBy(p => p.ProductPrice).Join((product, supplier) => product.ProductId == supplier.ProductId).Execute();
            foreach (var item in result)
            {
                if (item is ValueTuple<ProductDetails, SupplierDetails> tuple)
                {
                    var product = tuple.Item1;
                    var suplier = tuple.Item2;
                    Console.WriteLine($"Product ID: {product.ProductId}, Name: {product.ProductName}, Price: {product.ProductPrice}, Category: {product.ProductCategory}");
                    Console.WriteLine($"Supplier ID: {suplier.SupplierID}, Name: {suplier.SupplierName}");
                    Console.WriteLine();
                }
                else if (item is ProductDetails product)
                {
                    Console.WriteLine($"Product ID: {product.ProductId}, Name: {product.ProductName}, Price: {product.ProductPrice}, Category: {product.ProductCategory}");
                }
            }
        }
    }
}