namespace List
{
    /// <summary>
    /// Contains the main method, which serves as the entry point of the application.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// The entry point of the application.
        /// The method marks the beginning of the program execution.
        /// </summary>
        public static void Main()
        {
            string book;
            bool isExitSelected = false;
            do
            {
                Console.WriteLine("\n========= BOOK MENU =========");
                Console.WriteLine("[1] Add 5 books");
                Console.WriteLine("[2] Remove a book");
                Console.WriteLine("[3] Search for a book by title");
                Console.WriteLine("[4] Display all book titles");
                Console.WriteLine("[0] Exit");
                Console.WriteLine("=============================");
                Console.Write("\nPlease enter your choice: ");
                if (int.TryParse(Console.ReadLine(), out int userChoice))
                {
                    switch (userChoice)
                    {
                        case 1:
                            InputHandler.GetBookTitles();
                            break;
                        case 2:
                            if (!ListManager<string>.IsBookListEmpty())
                            {
                                ListManager<string>.DisplayBookTitles();
                                Console.Write("\nEnter book title to be deleted : ");
                                book = InputHandler.GetBookTitle();
                                ListManager<string>.RemoveBook(book);
                            }

                            break;
                        case 3:
                            if (!ListManager<string>.IsBookListEmpty())
                            {
                                Console.Write("Enter the book title to be searched : ");
                                book = InputHandler.GetBookTitle();
                                ListManager<string>.SearchBookTitle(book);
                            }

                            break;
                        case 4:
                            if (!ListManager<string>.IsBookListEmpty())
                            {
                                ListManager<string>.DisplayBookTitles();
                            }

                            break;
                        case 0:
                            isExitSelected = true;
                            break;
                        default:
                            Console.WriteLine("\nInvalid choice. Please enter 1-3 to perform list  operation or 0 to exit.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("\nInvalid choice. Please enter 1-3 to perform list  operation or 0 to exit.");
                }
            }
            while (!isExitSelected);
         }
    }
}