using ShoppingApplication.Model;
using ShoppingApplication.ViewModel;

namespace ShoppingApplication.View
{
    /// <summary>
    /// Provides utility to get inputs from user.
    /// </summary>
    public class InputHandler
    {
        /// <summary>
        /// Reads user's menu choice from the console.
        /// </summary>
        /// <param name="numberOfMenuAvailable">Represents the total number of menu options available</param>
        /// <returns>An integer representing the user's menu selection. Returns -1 if the input is invalid.</returns>
        public int ReadUserMenuChoice(int numberOfMenuAvailable)
        {
            Validator validator = new Validator();
            bool isValidMenu = false;
            int userMenuChoice = 0;
            while (!isValidMenu)
            {
                if (int.TryParse(Console.ReadLine(), out userMenuChoice))
                {
                    isValidMenu = validator.IsValidMenuChoice(userMenuChoice, numberOfMenuAvailable);
                }
                else
                {
                    Console.WriteLine("Select only the menu displayed above.");
                }
            }

            return userMenuChoice;
        }

        /// <summary>
        /// Allows user to select a serial number of the product to add in the cart.
        /// </summary>
        /// <param name="operationToBePerformed">The user operation to edit or select the product.</param>
        public void SelectProduct(string operationToBePerformed)
        {
            Validator validator = new Validator();
            CartManager cartManager = new CartManager();

            Console.Write("Select product name or serial number to be added in the cart: ");
            string input = Console.ReadLine() !.Trim();

            int productIndex = -1;

            if (int.TryParse(input, out int productSelected))
            {
                if (productSelected > 0 && productSelected <= Products.ProductsCatalog.Count)
                {
                    productIndex = productSelected - 1;
                }
            }
            else
            {
                productIndex = Products.ProductsCatalog
                    .FindIndex(p => p.Name.Equals(input, StringComparison.OrdinalIgnoreCase));
            }

            if (productIndex == -1)
            {
                Console.WriteLine("Invalid product selected");
                return;
            }

            if (!validator.IsProductInCart(productIndex))
            {
                cartManager.AddProductToCart(productIndex + 1);
            }
        }

        /// <summary>
        /// Reads the new quantity of the product provided by the user.
        /// </summary>
        /// <param name="index">The index of the product's quantity to be edited.</param>
        /// <returns>The valid quantity of the product provided by the user.</returns>
        public int GetValidProductQuantity(int index)
        {
            int quantity = 0;
            bool isValidQuantity = false;
            int productQuantityInStock = Products.ProductsCatalog[index].Quantity;
            while (!isValidQuantity)
            {
                Console.Write("\nEnter the quantity of product required:");
                if (productQuantityInStock < 0)
                {
                    Console.WriteLine("Product out of stock.");
                }
                else if (int.TryParse(Console.ReadLine(), out quantity) && quantity > 0 && quantity <= productQuantityInStock)
                {
                    isValidQuantity = true;
                }
                else if (quantity > productQuantityInStock)
                {
                    Console.WriteLine($"Only limkted stock is available {productQuantityInStock} ");
                }
                else
                {
                    Console.WriteLine("Invalid quantity");
                }
            }

            return quantity;
        }

        /// <summary>
        /// Reads the password from the user.
        /// </summary>
        /// <returns>Returns the password from the user.</returns>
        public string GetLoginPassword()
        {
            string password = string.Empty;
            bool isPasswordEntered = false;
            Console.Write("Enter password: ");
            do
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Enter && key.Key != ConsoleKey.Backspace)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Enter)
                {
                    isPasswordEntered = true;
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
            }
            while (!isPasswordEntered);

            return password;
        }

        /// <summary>
        /// Reads new email id from the user.
        /// </summary>
        /// <returns>The valid email id provided by the user.</returns>
        public string GetNewUserEmailId()
        {
            Validator validator = new Validator();
            string userEmailId = string.Empty;
            bool isValidUserId = false;
            do
            {
                Console.Write("Enter mail id:");
                userEmailId = Console.ReadLine()!;
                isValidUserId = validator.IsValidEmail(userEmailId);
            }
            while (!isValidUserId);

            return userEmailId;
        }

        /// <summary>
        /// Reads the user phone number from the console
        /// </summary>
        /// <returns>The valid user phone number.</returns>
        public string GetUserPhoneNumber()
        {
            Validator validator = new Validator();
            string userPhoneNumber = string.Empty;
            bool isValidUserPhoneNumber = false;
            while (!isValidUserPhoneNumber)
            {
                Console.Write("Enter phone number: ");
                userPhoneNumber = Console.ReadLine() !;
                isValidUserPhoneNumber = validator.IsValidPhoneNumber(userPhoneNumber);
            }

            return userPhoneNumber;
        }

        /// <summary>
        /// Gets password from the user.
        /// </summary>
        /// <returns>The password provided by the user</returns>
        public string GetPassword()
        {
            Validator validator = new Validator();
            string password = string.Empty;
            bool isValidPassword = false;
            Console.Write("Enter password: ");
            do
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Enter && key.Key != ConsoleKey.Backspace)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Enter)
                {
                    isValidPassword = validator.IsValidPassword(password);
                    if (!isValidPassword)
                    {
                        password = " ";
                        Console.Write("Enter password : ");
                    }
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
            }
            while (!isValidPassword);

            return password;
        }

        /// <summary>
        /// Prompts the user to enter their email address and returns it.
        /// </summary>
        /// <returns>
        /// The email address entered by the user.
        /// </returns>
        public string GetEmail()
        {
            Console.Write("Enter user name email id:");
            string email = Console.ReadLine() !;
            return email;
        }

        /// <summary>
        /// Prompts the user to enter their phone number and returns it.
        /// </summary>
        /// <returns>
        /// The phone number entered by the user.
        /// </returns>
        public string GetPhoneNumber()
        {
            Console.Write("Enter phone number :");
            string phoneNumber = Console.ReadLine() !;
            return phoneNumber;
        }
    }
}
