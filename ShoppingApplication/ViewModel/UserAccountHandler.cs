using ShoppingApplication.Model;
using ShoppingApplication.Security;
using ShoppingApplication.Services;
using ShoppingApplication.View;

namespace ShoppingApplication.ViewModel
{
    /// <summary>
    /// Handles user account operations such as registration, login, and password reset.
    /// </summary>
    internal class UserAccountHandler
    {
        /// <summary>
        /// Gets or sets the list of registered users.
        /// </summary>
        /// <value>A list of <see cref="User"/> objects representing registered users.</value>
        public static List<User> Users { get; set; } = new List<User>();

        /// <summary>
        /// Resets the password of an existing user after validating their email and phone number.
        /// </summary>
        public void ResetPassword()
        {
            InputHandler inputHandler = new InputHandler();

            string password;

            string userEmailID = inputHandler.GetEmail();
            string userPhoneNumber = inputHandler.GetPhoneNumber();
            User user = UserAccountHandler.Users.FirstOrDefault(user => user.EmailId == userEmailID && user.PhoneNumber == userPhoneNumber) !;

            if (user == null)
            {
                Console.WriteLine("No account found with the provided email and phone number.");
            }
            else
            {
                PasswordHasher passwordHasher = new PasswordHasher();
                UserService userService = new UserService();

                password = inputHandler.GetPassword();
                user.Password = passwordHasher.HashPassword(password);
                userService.SaveUsersToJson();
            }
        }

        /// <summary>
        /// Handles user login by prompting for email/phone number and password.
        /// Redirects to the user menu if credentials are valid.
        /// </summary>
        public void LoginUser()
        {
            Validator validator = new Validator();
            PasswordHasher passwordHasher = new PasswordHasher();
            InputHandler inputHandler = new InputHandler();

            Console.Write("Enter user name [email id / phone number]:");
            string userName = Console.ReadLine() !;
            string password = passwordHasher.HashPassword(inputHandler.GetLoginPassword());

            if (validator.IsValidLoginCredentials(userName, password))
            {
                User user = UserAccountHandler.Users.FirstOrDefault(u => u.EmailId == userName || u.PhoneNumber == userName) !;
                MenuHandler menuHandler = new MenuHandler();
                menuHandler.HandleUserShoppingMenu(user!.PhoneNumber!);
            }
            else
            {
                Console.WriteLine("\nInvalid credentials.");
            }
        }

        /// <summary>
        /// Registers a new user by collecting email, phone number, and password,
        /// then saves the user data and creates a cart file for them.
        /// </summary>
        public void RegisterUser()
        {
            UserService userService = new UserService();
            CartService cartService = new CartService();
            PasswordHasher passwordHasher = new PasswordHasher();
            InputHandler inputHandler = new InputHandler();
            User userDetails = new User();

            string userId;
            string userPhoneNumber;
            string password;

            userId = inputHandler.GetNewUserEmailId();
            userPhoneNumber = inputHandler.GetUserPhoneNumber();
            password = inputHandler.GetPassword();

            userDetails.EmailId = userId;
            userDetails.PhoneNumber = userPhoneNumber;
            userDetails.Password = passwordHasher.HashPassword(password);

            Users.Add(userDetails);
            userService.SaveUsersToJson();
            cartService.CreateUserCartFile(userPhoneNumber);
        }
    }
}
