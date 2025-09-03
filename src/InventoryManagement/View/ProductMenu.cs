using InventoryManagement.Controller;
using InventoryManagement.Model;

namespace InventoryManagement.View
{
    /// <summary>
    /// It represents the entry point of the application.
    /// It contains the Main function.
    /// The main function contains the users choice to Add , view , delete , edit or search products.
    /// </summary>
    internal class ProductMenu
    {
        /// <summary>
        /// productDetails is the List to store all Products.
        /// </summary>
        private static List<ProductDetails> productDetails = new List<ProductDetails>();

        /// <summary>
        /// This is the entry point where the program begins.
        /// It contains the users choice to Add , view , delete , edit or search products.
        /// </summary>
        public static void Main()
        {
            bool exit = false;
            Console.WriteLine("Inventory Management");
            Console.WriteLine("--------------------");
            while (!exit)
            {
                Console.WriteLine("Enter:");
                Console.WriteLine("     [1]-To add a product");
                Console.WriteLine("     [2]-To view a product");
                Console.WriteLine("     [3]-To edit a product");
                Console.WriteLine("     [4]-To delete a product");
                Console.WriteLine("     [5]-To search a product");
                Console.WriteLine("     [6]-Exit");
                Console.WriteLine("Enter: ");
                int userChoice;
                if (int.TryParse(Console.ReadLine(), out userChoice))
                {
                    switch (userChoice)
                    {
                        case 1:
                            ProductManager.AddProduct(productDetails);
                            break;
                        case 2:
                            ProductManager.ViewProduct(productDetails);
                            break;
                        case 3:
                            ProductManager.EditProduct(productDetails);
                            break;
                        case 4:
                            ProductManager.ViewProduct(productDetails);
                            ProductManager.DeleteProduct(productDetails);
                            break;
                        case 5:
                            ProductManager.SearchProduct(productDetails);
                            break;
                        case 6:
                            exit = true;
                            break;
                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input");
                }
            }
        }
    }
}
