using ConsoleTables;
using InventoryManagement.Controller;

namespace InventoryManagement.Model
{
    /// <summary>
    /// Product Manager is a class which contains methods to add,search,delete,edit or view products.
    /// </summary>
    public class ProductManager
    {
        /// <summary>
        /// AddProduct method is performed to add a product to the list.
        /// </summary>
        /// <param name="productDetails"> passes the object.</param>
        public static void AddProduct(List<ProductDetails> productDetails)
        {
            string? id, name;
            int quantity;
            double price;
            id = AddId(productDetails);
            name = AddName(productDetails);
            quantity = AddQuantity(productDetails);
            price = AddPrice(productDetails);
            ProductDetails p = new ProductDetails(id, name, quantity, price);
            if (Validations.IsValidID(id, productDetails) && Validations.IsValidQuantity(quantity) && Validations.IsValidPrice(price))
            {
                productDetails.Add(p);
            }
        }

        /// <summary>
        /// Validates and stores users ID.
        /// </summary>
        /// <param name="productDetails">Contains product name,ID,quantity in list.</param>
        /// <returns>Users id to add in list.</returns>
        public static string AddId(List<ProductDetails> productDetails)
        {
            string? id;
            do
            {
                Console.WriteLine("Enter product ID: ");
                id = Console.ReadLine() !;
                if (string.IsNullOrEmpty(id))
                {
                    Console.WriteLine("Invalid input");
                }
            }
            while (!Validations.IsValidID(id, productDetails) || string.IsNullOrEmpty(id));
            return id;
        }

        /// <summary>
        /// Validates and stores users Name.
        /// </summary>
        /// <param name="productDetails">Contains product name,ID,quantity in list.</param>
        /// <returns>Users name to add in list.</returns>
        public static string AddName(List<ProductDetails> productDetails)
        {
            string? name;
            do
            {
                Console.WriteLine("Enter product name: ");
                name = Console.ReadLine()!;
                if (string.IsNullOrEmpty(name))
                {
                    Console.WriteLine("Invalid input");
                }
            }

            while (string.IsNullOrEmpty(name));
            return name;
        }

        /// <summary>
        /// Validates and stores products quantity.
        /// </summary>
        /// <param name="productDetails">Contains product name,ID,quantity in list.</param>
        /// <returns>Users name to add in list.</returns>
        public static int AddQuantity(List<ProductDetails> productDetails)
        {
            int quantity;
            do
            {
                Console.WriteLine("Enter product's quantity: ");
                int.TryParse(Console.ReadLine(), out quantity);
            }
            while (!Validations.IsValidQuantity(quantity));
            return quantity;
        }

        /// <summary>
        /// Validates and stores products price.
        /// </summary>
        /// <param name="productDetails">Contains product name,ID,quantity in list.</param>
        /// <returns>Products price to add in list.</returns>
        public static double AddPrice(List<ProductDetails> productDetails)
        {
            double price;
            do
            {
                Console.WriteLine("Enter product's prize: ");
                double.TryParse(Console.ReadLine(), out price);
            }
            while (!Validations.IsValidPrice(price));
            return price;
        }

        /// <summary>
        /// This method displays all the items stored in-memory.
        /// </summary>
        /// <param name="productDetails"> Contains product name,ID,quantity in list.</param>
        public static void ViewProduct(List<ProductDetails> productDetails)
        {
            if (Validations.IsProductEmpty(productDetails))
            {
                var table = new ConsoleTable("S.NO", "Product ID", "Product Name", "Price", "Quantity");
                int i = 1;
                foreach (var product in productDetails)
                {
                    table.AddRow(i++, product.ProductId, product.ProductName, product.ProductPrice, product.ProductQuantity);
                }

                table.Write();
            }
        }

        /// <summary>
        /// This method deletes the product details stored in-memory.
        /// </summary>
        /// <param name="productDetails"> passes the object.</param>
        public static void DeleteProduct(List<ProductDetails> productDetails)
        {
            if (Validations.IsProductEmpty(productDetails))
            {
                Console.WriteLine("Enter ID to be deleted: ");
                string? idToFind = Console.ReadLine();
                var found = productDetails.Find(p => p.ProductId == idToFind);
                if (found != null)
                {
                    productDetails.Remove(found);
                    Console.WriteLine("Product deleted.");
                }
                else
                {
                    Console.WriteLine("Product Id does'nt exists.");
                }
            }
        }

        /// <summary>
        ///  This method deletes the item stored in-memory.
        /// </summary>
        /// <param name="productDetails">Contains product name,ID,quantity in list.</param>
        public static void SearchProduct(List<ProductDetails> productDetails)
        {
            if (Validations.IsProductEmpty(productDetails))
            {
                Console.WriteLine("Enter the product ID or Name to be searched: ");
                var itemToSearch = Console.ReadLine();
                var findId = productDetails.Find(p => p.ProductId == itemToSearch);
                var findName = productDetails.FindAll(p => p.ProductName == itemToSearch);
                if (findId != null)
                {
                    Console.WriteLine("Product Details:");
                    Console.WriteLine("----------------");
                    Console.WriteLine("Product ID      : " + findId.ProductId);
                    Console.WriteLine("Product name    : " + findId.ProductName);
                    Console.WriteLine("Product quantity: " + findId.ProductQuantity);
                    Console.WriteLine("Product prize   : " + findId.ProductPrice);
                }

                if (findName.Count > 0)
                {
                    foreach (var name in findName)
                    {
                        Console.WriteLine("Product Details:");
                        Console.WriteLine("----------------");
                        Console.WriteLine("Product ID      : " + name.ProductId);
                        Console.WriteLine("Product name    : " + name.ProductName);
                        Console.WriteLine("Product quantity: " + name.ProductQuantity);
                        Console.WriteLine("Product prize   : " + name.ProductPrice);
                    }
                }
                else
                {
                    Console.WriteLine("Product not found.");
                }
            }
        }

        /// <summary>
        /// This method is used to edit an item stored in-memory.
        /// </summary>
        /// <param name="productDetails"> Contains a list of product details </param>
        public static void EditProduct(List<ProductDetails> productDetails)
        {
            if (Validations.IsProductEmpty(productDetails))
            {
                Console.WriteLine(" Enter the product ID to be edited: ");
                var itemToEdit = Console.ReadLine();
                var findId = productDetails.Find(p => p.ProductId == itemToEdit);
                if (findId != null)
                {
                    Console.WriteLine("Product Details:");
                    Console.WriteLine("---------------:");
                    Console.WriteLine("Product Id      : " + findId.ProductId);
                    Console.WriteLine("Product name    : " + findId.ProductName);
                    Console.WriteLine("Product quantity: " + findId.ProductQuantity);
                    Console.WriteLine("Product prize   : " + findId.ProductPrice);
                    Console.WriteLine("Enter new detail of the product:");
                    AddProduct(productDetails);
                    productDetails.Remove(findId);
                }
                else
                {
                    Console.WriteLine("Product ID does'nt exists.");
                }
            }
        }
    }
}
