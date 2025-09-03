namespace Task3.Model
{
    /// <summary>
    /// It is a custom class to handle user inputs.
    /// </summary>
    public class InvalidUserInputException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidUserInputException"/> class.
        /// </summary>
        /// <param name="message">It represents the message to be printed in Console when error occurs.</param>
        public InvalidUserInputException(string message)
            : base(message)
        {
        }
    }
}
