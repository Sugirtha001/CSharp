using System.Text.RegularExpressions;
using ShoppingApplication.Model;

namespace ShoppingApplication.ViewModel
{
    /// <summary>
    /// Provides utility to validate user inputs.
    /// </summary>
    internal class Validator
    {
        /// <summary>
        /// Validates the menu option entered by the user.
        /// </summary>
        /// <param name="userMenuChoice">The menu option selected by the user.</param>
        /// <param name="numberOfMenuAvailable">Represents the total number of menu options available.</param>
        /// <returns>True, when the menu selected by the user is valid, otherwise false.</returns>
        public bool IsValidMenuChoice(int userMenuChoice, int numberOfMenuAvailable)
        {
            bool isValidMenu = false;
            if (userMenuChoice >= 0 && userMenuChoice <= numberOfMenuAvailable)
            {
                isValidMenu = true;
            }

            return isValidMenu;
        }

        /// <summary>
        /// Validates whether the products are available to purchase.
        /// </summary>
        /// <returns>False, when the product list is not empty, otherwise true.</returns>
        public bool IsProductsEmpty()
        {
            bool isProductEmpty = false;
            if (Products.ProductsCatalog.Count == 0)
            {
                Console.WriteLine("No products are available to purchase.");
                isProductEmpty = true;
            }

            return isProductEmpty;
        }

        /// <summary>
        /// Validates whether the cart is empty.
        /// </summary>
        /// <returns>False, when the cart is not empty, otherwise true.</returns>
        public bool IsCartEmpty()
        {
            bool isCartEmpty = false;
            if (CartManager.ProductCart.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
                isCartEmpty = true;
            }

            return isCartEmpty;
        }

        /// <summary>
        /// Validates whether the product is already added to the cart.
        /// </summary>
        /// <param name="indexOfProduct">The index of the product selected to be add in the cart.</param>
        /// <returns>True, when the product exists in the cart, otherwise, false.</returns>
        public bool IsProductInCart(int indexOfProduct)
        {
            string productName = Products.ProductsCatalog[indexOfProduct].Name!;
            bool isProductAlreadyInCart = CartManager.ProductCart.Any(product => product.ProductName == Products.ProductsCatalog[indexOfProduct].Name);

            if (isProductAlreadyInCart)
            {
                Console.WriteLine($"{productName} is already added to your cart.");
            }

            return isProductAlreadyInCart;
        }

        /// <summary>
        /// Checks whether the specified email id is valid.
        /// </summary>
        /// <param name="userEmail">The email address to validate.</param>
        /// <returns>True if the email is valid; otherwise, false</returns>
        public bool IsValidEmail(string userEmail)
        {
            bool isValidEmail = true;
            bool isDuplicateEmailID = UserAccountHandler.Users.Any(user => user.EmailId == userEmail);

            if (string.IsNullOrEmpty(userEmail) || string.IsNullOrWhiteSpace(userEmail))
            {
                Console.WriteLine("\nEmail must not be empty.\n");
                isValidEmail = false;
            }
            else if (!this.IsEmailFormatted(userEmail))
            {
                Console.WriteLine("\nPlease enter a vail mail ID.");
                Console.WriteLine("Your email should include:");
                Console.WriteLine("           - Letters, numbers, and underscores only.");
                Console.WriteLine("           - Must contain “@” followed by a string which is further followed by a valid domain suffix [.com or .in etc.] ");
                Console.WriteLine("Example: abc@gmail.com \n");
                isValidEmail = false;
            }
            else if (isDuplicateEmailID)
            {
                isValidEmail = false;
                Console.WriteLine("Email id is already registered.");
            }

            return isValidEmail;
        }

        /// <summary>
        /// Checks whether the specified number provided by the user is duplicate.
        /// </summary>
        /// <param name="userNumber">The user’s number to validate.</param>
        /// <returns>True, if the number exists; otherwise, False.</returns>
        public bool IsValidPhoneNumber(string userNumber)
        {
            bool isNumberReadyToAdd = true;
            bool isDuplicatePhoneNumber = UserAccountHandler.Users.Any(user => user.PhoneNumber == userNumber);

            if (string.IsNullOrEmpty(userNumber) || string.IsNullOrWhiteSpace(userNumber))
            {
                Console.WriteLine("Number must not be empty.");
                isNumberReadyToAdd = false;
            }
            else if (isDuplicatePhoneNumber)
            {
                isNumberReadyToAdd = false;
                Console.WriteLine("Number already exists in your contact list.");
            }
            else if (userNumber[0] == '0')
            {
                Console.WriteLine("First digit of the number must not be Zero.");
                isNumberReadyToAdd = false;
            }
            else if (!this.IsNumberFormatted(userNumber))
            {
                Console.WriteLine("Phone number must exactly be of 10 digits.");
                isNumberReadyToAdd = false;
            }

            return isNumberReadyToAdd;
        }

        /// <summary>
        /// Validates whether a password meets security requirements.
        /// </summary>
        /// <param name="password">The password to validate.</param>
        /// <returns>True if the password meets all requirements; otherwise, false.</returns>
        public bool IsValidPassword(string password)
        {
            bool isValidPassword = false;
            string pattern = "^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,15}$";
            if (Regex.IsMatch(password, pattern))
            {
                Console.WriteLine("\nUser account registered successfully.");
                isValidPassword = true;
            }
            else
            {
                Console.WriteLine("\nInvalid password");
                Console.WriteLine("Password must be 8 to 15 characters long and include at least one uppercase letter, one lowercase letter,one special character and one number");
            }

            return isValidPassword;
        }

        /// <summary>
        /// Validates a user's login credentials against the stored user accounts.
        /// </summary>
        /// <param name="userName">The user's email or phone number used as the login identifier.</param>
        /// <param name="password">The user's password.</param>
        /// <returns>True, if a matching user account exists and the password is correct; otherwise, False.</returns>
        public bool IsValidLoginCredentials(string userName, string password)
        {
            bool isValidPassword;
            User user = UserAccountHandler.Users.FirstOrDefault(u => u.EmailId == userName || u.PhoneNumber == userName) !;

            if (user == null)
            {
                isValidPassword = false;
            }
            else
            {
                isValidPassword = user.Password == password;
            }

            return isValidPassword;
        }

        /// <summary>
        /// Validates whether the given input is a valid product ID.
        /// A valid product ID must start with the letter 'S' (case-insensitive)
        /// followed by exactly three digits (e.g., S123).
        /// </summary>
        /// <param name="productId">The product ID entered by the user.</param>
        /// <returns>True if the input matches the required product ID format; otherwise, false.</returns>
        public bool IsValidProductId(string? productId)
        {
            bool isValidId = string.IsNullOrWhiteSpace(productId) &&
                   Regex.IsMatch(productId, @"^[sS]\d{3}$");
            return isValidId;
        }

        /// <summary>
        /// Validates whether the given input is a non-empty text value
        /// and does not consist only of numeric characters.
        /// </summary>
        /// <param name="productDetail">The text value entered by the user.</param>
        /// <returns>True if the input is not null, not empty, not whitespace,
        /// and is not a purely numeric value; otherwise, false.
        /// </returns>
        public bool IsValidText(string? productDetail)
        {
            bool isValidText = string.IsNullOrWhiteSpace(productDetail) &&
                   !double.TryParse(productDetail, out _);
            return isValidText;
        }

        /// <summary>
        /// Validates whether the given input is a valid product type.
        /// The product type must be a non-empty, non-numeric text value.
        /// </summary>
        /// <param name="productType">The product type entered by the user.</param>
        /// <returns>
        /// True if the input represents a valid product type; otherwise, false.
        /// </returns>
        public bool IsValidProductType(string? productType)
        {
            bool isValidProductType = string.IsNullOrWhiteSpace(productType) &&
                   !double.TryParse(productType, out _);
            return isValidProductType;
        }

        private bool IsNumberFormatted(string userNumber)
        {
            return long.TryParse(userNumber, out _) && userNumber.Length == 10;
        }

        private bool IsEmailFormatted(string userEmail)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(userEmail, pattern, RegexOptions.IgnoreCase);
        }
    }
}
