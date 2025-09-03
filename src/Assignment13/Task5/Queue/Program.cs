using System.Text.RegularExpressions;

namespace Queue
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
            Console.WriteLine("Enter 5 names : ");
            Console.WriteLine("===============\n");
            GetNames();
            QueueOperator<string>.DisplayNames();
        }

        private static void GetNames()
        {
            string name;
            for (int i = 0; i < 5; i++)
            {
                do
                {
                    Console.Write($"Enter the name {i + 1}: ");
                    name = Console.ReadLine() !;
                }
                while (!IsValidName(name));
                QueueOperator<string>.AddElementInQueue(name);
            }
        }

        private static bool IsValidName(string name)
        {
            bool isValidName = true;
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name must not be blank or empty.");
                isValidName = false;
            }
            else if (!Regex.IsMatch(name, @"^[A-Za-z\s]+$"))
            {
                Console.WriteLine("Name must contain only letters, spaces");
                isValidName = false;
            }

            return isValidName;
        }
    }
}