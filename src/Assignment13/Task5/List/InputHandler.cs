namespace List
{
    /// <summary>
    /// Contains methods to handle user inputs.
    /// </summary>
    public static class InputHandler
    {
        /// <summary>
        /// Gets 5 book titles from the user.
        /// </summary>
        public static void GetBookTitles()
        {
            for (int count = 0; count < 5; count++)
            {
                bool isNotValidBookTitle = true;
                while (isNotValidBookTitle)
                {
                    Console.Write("Enter the book title :");
                    string title = Console.ReadLine() !;
                    if (IsValidBookTitle(title))
                    {
                        ListManager<string>.AddBookTitle(title);
                        isNotValidBookTitle = false;
                    }
                }
            }
        }

        /// <summary>
        /// Gets a specific book title from the user to search or remove it from the list <see cref="ListManager{T}._bookTitles"/>
        /// </summary>
        /// <returns>The book name to be searched or removed.</returns>
        public static string GetBookTitle()
        {
            string bookTitle = Console.ReadLine() !;
            return bookTitle;
        }

        private static bool IsValidBookTitle(string title)
        {
            string specialCharactersAndNumbers = "~`!@#$%^&*()_+}{:><,.';][=-0987654321|/?";
            bool isValidBookTitle = true;
            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Book title should not be blank or empty.");
                isValidBookTitle = false;
            }
            else if (title.Any(character => specialCharactersAndNumbers.Contains(character)))
            {
                Console.WriteLine("Book title should not contain any digits or special characters.");
                isValidBookTitle = false;
            }

            return isValidBookTitle;
        }
    }
}
