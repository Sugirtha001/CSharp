using ShoppingApplication.Model;
using ShoppingApplication.Services;
using ShoppingApplication.ViewModel;

namespace Assignments
{
    /// <summary>
    /// Represents the main entry point of the application.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// The main entry point of the application.
        /// </summary>
        public static void Main()
        {
            ProductService productService = new ProductService();
            UserService userService = new UserService();
            Products productViewModel = new Products();

            Products.ProductsCatalog = productService.LoadProductDetails("ProductDetails.json");
            userService.LoadUsersFromJson("UserDetails.json");

            if (Products.ProductsCatalog != null)
            {
                MenuHandler menuHandler = new MenuHandler();
                menuHandler.HandleAdminOrUserEntry();
            }
        }
    }
}