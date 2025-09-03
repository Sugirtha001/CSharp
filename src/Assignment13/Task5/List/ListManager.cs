namespace List
{
    /// <summary>
    /// Contains methods to add 5 book titles to the list, To search for a particular title of the book, Remove a books's title from the list.
    /// </summary>
    /// <typeparam name="T">Represents the type of the book title , typically a string.</typeparam>
    public static class ListManager<T>
    {
        private static List<T> _bookTitles = new List<T>();

        /// <summary>
        /// Adds the book title to the list <see cref="_bookTitles"/>.
        /// </summary>
        /// <param name="bookTitle">Represents the books title. </param>
        public static void AddBookTitle(T bookTitle)
        {
            _bookTitles.Add(bookTitle);
        }

        /// <summary>
        /// Search a specific book title entered by user in the list <see cref="_bookTitles"/>.
        /// </summary>
        /// <param name="bookTitle">Represents the title of the book to be searched.</param>
        public static void SearchBookTitle(T bookTitle)
        {
            if (_bookTitles.Contains(bookTitle))
            {
                Console.WriteLine($"{bookTitle} is available in your list.");
            }
            else
            {
                Console.WriteLine($"{bookTitle} is not available in your list.");
            }
        }

        /// <summary>
        /// Removes a specific book title entered by user in the list <see cref="_bookTitles"/>.
        /// </summary>
        /// <param name="book">Represents the book title to be removed from the list <see cref="_bookTitles"/>.</param>
        public static void RemoveBook(T book)
        {
            if (_bookTitles.Contains(book))
            {
                _bookTitles.Remove(book);
                Console.WriteLine($"{book} removed successfully.");
            }
            else
            {
                Console.WriteLine($"No book named {book} was found in your list to remove.");
            }
        }

        /// <summary>
        /// Displays the book titles stored in the list <see cref="_bookTitles"/>.
        /// </summary>
        public static void DisplayBookTitles()
        {
            Console.WriteLine("\nBook titles :");
            Console.WriteLine("=============");
            foreach (T title in _bookTitles)
            {
                Console.WriteLine($" {title}");
            }
        }

        /// <summary>
        /// Checks the students records are empty or not.
        /// </summary>
        /// <returns>True , when student records are empty, otherwise false.</returns>
        public static bool IsBookListEmpty()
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
