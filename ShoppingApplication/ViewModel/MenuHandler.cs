using ShoppingApplication.Services;
using ShoppingApplication.View;

namespace ShoppingApplication.ViewModel
{
    /// <summary>
    /// Provides methods to handle all menu operations for admin and user interactions.
    /// </summary>
    internal class MenuHandler
    {
        /// <summary>
        /// Displays the main entry menu for selecting Admin or User operations.
        /// </summary>
        public void HandleAdminOrUserEntry()
        {
            bool isExitSelected = false;
            ConsoleWriter consoleWriter = new ConsoleWriter();
            InputHandler inputHandler = new InputHandler();

            while (!isExitSelected)
            {
                consoleWriter.ShowRoleSelectionMenu();
                int userChoice = inputHandler.ReadUserMenuChoice(3);
                switch (userChoice)
                {
                    case 0:
                        isExitSelected = true;
                        break;

                    case 1:
                        AdminLogin adminLogin = new AdminLogin();
                        adminLogin.LoginAdmin();
                        break;

                    case 2:
                        this.HandleUserAuthenticationMenu();
                        break;
                    default:
                        Console.WriteLine("\nInvalid menu option selected.");
                        break;
                }

                Console.ReadKey();
                Console.Clear();
            }
        }

        /// <summary>
        /// Displays and handles the admin menu operations such as adding or editing products.
        /// </summary>
        public void HandleAdminMenu()
        {
            bool isExitSelected = false;

            ConsoleWriter consoleWriter = new ConsoleWriter();
            AdminManager adminManager = new AdminManager();
            InputHandler inputHandler = new InputHandler();

            while (!isExitSelected)
            {
                consoleWriter.ShowAdminMenu();
                int userChoice = inputHandler.ReadUserMenuChoice(3);

                switch (userChoice)
                {
                    case 0:
                        isExitSelected = true;
                        break;

                    case 1:
                        adminManager.AddNewProduct();
                        break;

                    case 2:
                        adminManager.EditExistingProduct();
                        break;

                    case 3:
                        consoleWriter.ShowProductCatalog();
                        break;

                    default:
                        Console.WriteLine("\nInvalid menu option selected.");
                        break;
                }

                Console.ReadKey();
                Console.Clear();
            }
        }

        /// <summary>
        /// Handles the menu operation to perform login or sign up functionalities based on user selection.
        /// </summary>
        public void HandleUserAuthenticationMenu()
        {
            UserAccountHandler userAccountHandler = new UserAccountHandler();
            InputHandler inputHandler = new InputHandler();

            bool isExitSelected = false;

            while (!isExitSelected)
            {
                ConsoleWriter consoleWriter = new ConsoleWriter();
                consoleWriter.ShowUserAuthMenu();
                int userChoice = inputHandler.ReadUserMenuChoice(3);

                switch (userChoice)
                {
                    case 0:
                        isExitSelected = true;
                        break;
                    case 1:
                        userAccountHandler.LoginUser();
                        break;
                    case 2:
                        userAccountHandler.RegisterUser();
                        break;
                    case 3:
                        userAccountHandler.ResetPassword();
                        break;
                    default:
                        Console.WriteLine("\nInvalid menu option selected.");
                        break;
                }

                Console.ReadKey();
                Console.Clear();
            }
        }

        /// <summary>
        /// Performs user menu operations to based on user selection.
        /// </summary>
        /// <param name="userId">user id</param>
        public void HandleUserShoppingMenu(string userId)
        {
            bool isExitSelected = false;
            while (!isExitSelected)
            {
                ConsoleWriter consoleWriter = new ConsoleWriter();
                CartManager cartManager = new CartManager();
                CartService cartService = new CartService();
                InputHandler inputHandler = new InputHandler();

                string userFileName = Path.Combine("UserCarts", $"{userId}_cart.json");
                cartService.LoadCartFromJson(userFileName);
                consoleWriter.ShowProductCatalog();
                consoleWriter.ShowShoppingMenu();

                int userChoice = inputHandler.ReadUserMenuChoice(6);
                switch (userChoice)
                {
                    case 0:
                        CartManager.ProductCart.Clear();
                        isExitSelected = true;
                        break;
                    case 1:
                        inputHandler.SelectProduct("to be added in the cart:");
                        cartService.SaveCartToJson(userFileName);
                        break;
                    case 2:
                        cartManager.RemoveItemFromCart();
                        cartService.SaveCartToJson(userFileName);
                        break;
                    case 3:
                        cartManager.EditQuantityOfProduct();
                        cartService.SaveCartToJson(userFileName);
                        break;
                    case 4:
                        consoleWriter.DisplayCartItems();
                        break;
                    case 5:
                        consoleWriter.ShowInvoice();
                        CartManager.ProductCart.Clear();
                        cartService.SaveCartToJson(userFileName);
                        break;
                    case 6:
                        cartManager.CheckProductStock();
                        break;
                    default:
                        Console.WriteLine("Invalid menu option selected.");
                        break;
                }

                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
