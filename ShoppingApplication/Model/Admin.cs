namespace ShoppingApplication.Model
{
    /// <summary>
    /// Represents the administrator account for the Shopping Application
    /// </summary>
    internal class Admin
    {
        /// <summary>
        /// Gets or sets the unique identifier (email) of the administrator
        /// </summary>
        /// <value>The email id for the administrator account.</value>
        public static string Id { get; set; } = "admin@ShoppingApp.com";

        /// <summary>
        /// Gets or sets the password of the administrator account.
        /// </summary>
        /// <value>The the password of the administrator account as string.</value>
        public static string Password { get; set; } = "@AdminShoppingApp26";
    }
}
