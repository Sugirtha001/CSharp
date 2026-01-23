using ShoppingApplication.Model;

namespace ShoppingApplication.ViewModel
{
    /// <summary>
    /// Handles login operations for the admin account.
    /// </summary>
    internal class AdminLogin
    {
        /// <summary>
        /// Prompts the admin for credentials and handles login.
        /// If the credentials are valid, opens the admin menu.
        /// </summary>
        public void LoginAdmin()
        {
            UserAccountHandler userAccountHandler = new UserAccountHandler();
            Console.Write("Enter mail id: ");
            string userName = Console.ReadLine() !;
            string password = userAccountHandler.GetPassword();
            if (userName == Admin.Id && password == Admin.Password)
            {
                MenuHandler menuHandler = new MenuHandler();
                menuHandler.HandleAdminMenu();
            }
            else
            {
                Console.WriteLine("Invalid credentials.");
            }
        }
    }
}
