using System.Text.RegularExpressions;

namespace Task3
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
            Queue<string> names = new Queue<string>();
            GetNames(names);
            DisplayNames(names);
        }

        private static void GetNames(Queue<string> names)
        {
            string name;
            Console.WriteLine("Enter 5 names : ");
            Console.WriteLine("===============\n");
            for (int nameCount = 1; nameCount <= 5; nameCount++)
            {
                bool isValidName = false;
                do
                {
                    Console.Write($"Enter the name {nameCount} :");
                    name = Console.ReadLine()!;
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Name must not be blank or empty.");
                    }
                    else if (!Regex.IsMatch(name, @"^[A-Za-z]+$"))
                    {
                        Console.WriteLine("Name must contain only alphabetic characters (A-Z or a-z).");
                    }
                    else
                    {
                        isValidName = true;
                    }
                }
                while (!isValidName);
                if(AddNames(name, names))
                {
                    Console.WriteLine($"{name} added successfully");
                }
            }

        }
        private static bool AddNames(string name, Queue<string> names)
        {
            names.Enqueue(name);
            bool isNameAdded = true;
            return isNameAdded;
        }
        private static void DisplayNames(Queue<string> names)
        {
            Console.WriteLine("\nNames : ");
            Console.WriteLine("=======");
            do
            {
                Console.WriteLine(names.Dequeue());
            }
            while (names.Count > 0);
        }
    }
}