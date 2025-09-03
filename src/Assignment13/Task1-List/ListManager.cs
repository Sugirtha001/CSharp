namespace Task1
{
    /// <summary>
    /// Provides methods to manage a list of book titles.
    /// Add, Remove, Search, and Display books.
    /// </summary>
    public static class ListManager
    {
        private static List<string> _bookTitles = new List<string>();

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
                    string title = GetBookTitle("added");
                    if (IsValidBookTitle(title))
                    {
                        if (AddBookTitle(title))
                        {
                            Console.WriteLine($"\n Book titled : {title} is added successfully.");
                        }

                        isNotValidBookTitle = false;
                    }
                }
            }
        }

        /// <summary>
        /// Search a specific book title entered by user in the list <see cref="_bookTitles"/>.
        /// </summary>
        public static void SearchBookTitle()
        {
            if (!IsBookListEmpty())
            {
                string bookTitle = GetBookTitle("searched");
                if (_bookTitles.Contains(bookTitle))
                {
                    Console.WriteLine($"{bookTitle} is available in the list.");
                }
                else
                {
                    Console.WriteLine($"{bookTitle} is not available in the list.");
                }
            }
        }

        /// <summary>
        /// Removes a specific book title entered by user in the list <see cref="_bookTitles"/>.
        /// </summary>
        /// <returns>
        /// True if the book was successfully removed;
        /// False if the list is empty or the book was not found.</returns>
        public static bool RemoveBook()
        {
            bool isBookTitleRemoved = false;
            if (!IsBookListEmpty())
            {
                DisplayBookTitles();
                string bookTitle = GetBookTitle("deleted");
                if (_bookTitles.Contains(bookTitle))
                {
                    _bookTitles.Remove(bookTitle);
                }
                else
                {
                    Console.WriteLine($"{bookTitle} is not found in your list.");
                }

                isBookTitleRemoved = true;
            }

            return isBookTitleRemoved;
        }

        /// <summary>
        /// Displays the book titles stored in the list <see cref="_bookTitles"/>.
        /// </summary>
        public static void DisplayBookTitles()
        {
            if (!IsBookListEmpty())
            {
                Console.WriteLine("\nBook titles :");
                Console.WriteLine("=============");
                foreach (string title in _bookTitles)
                {
                    Console.WriteLine($" {title}");
                }
            }
        }

        private static bool AddBookTitle(string title)
        {
            _bookTitles.Add(title);
            bool isBookAdded = true;
            return isBookAdded;
        }

        private static string GetBookTitle(string operationDescription)
        {
            Console.Write($"Enter book title to be {operationDescription} : ");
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
                    else if (_bookTitles.Contains(title))
                    {
                        Console.WriteLine($"The book title \"{title}\" already exists in the list.");
                        isValidBookTitle = false;
                    }

                    return isValidBookTitle;
        }

        private static bool IsBookListEmpty()
        {
            bool isBookListEmpty = false;
            if (_bookTitles.Count == 0)
            {
                Console.WriteLine("Book list is empty.");
                isBookListEmpty = true;
            }

            return isBookListEmpty;
        }
    }
}
