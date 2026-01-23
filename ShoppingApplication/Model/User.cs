  namespace ShoppingApplication.Model
{
    /// <summary>
    /// Provides utility to contain user information - user email id, user phone number, password.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Gets or Sets the email id of the user.
        /// </summary>
        /// <value>The email Id of the user as a string.</value>
        public string? EmailId { get; set; }

        /// <summary>
        /// Gets or Sets the phone number of the user.
        /// </summary>
        /// <value>The phone number of the user as string.</value>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Gets or Sets the password of the user.
        /// </summary>
        /// <value>The password of the user as string.</value>
        public string? Password { get; set; }
    }
}
