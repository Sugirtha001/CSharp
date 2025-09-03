namespace Task1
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
                            ListManager.GetBookTitles();
                            break;
                        case 2:
                            if (ListManager.RemoveBook())
                            {
                                Console.WriteLine("Book removed successfully.");
                            }

                            break;
                        case 3:
                            ListManager.SearchBookTitle();
                            break;
                        case 4:
                            ListManager.DisplayBookTitles();
                            break;
                        case 0:
                            isExitSelected = true;
                            Console.WriteLine("Thank you");
                            break;
                        default:
                            Console.WriteLine("\nInvalid choice. Please enter a valid number (0-4).");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("\n Invalid choice. Please enter a valid number (0-4).");
                }
            }
            while (!isExitSelected);

            Console.ReadKey();
         }
    }
}