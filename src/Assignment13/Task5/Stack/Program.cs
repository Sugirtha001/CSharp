using System.Text.RegularExpressions;

namespace Stack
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
            Console.WriteLine("Stack:\n");
            string word;
            word = GetInputWord();
            do
            {
                Console.Write("Enter a word : ");
                word = Console.ReadLine() !;
            }
            while (string.IsNullOrWhiteSpace(word));

            Console.WriteLine($"\nWord : {word}");
            Console.WriteLine($"Reversed word : {StackOperator<string>.ReverseTheWord(word)}");
        }

        private static string GetInputWord()
        {
            string word;
            do
            {
                Console.Write("Enter a word : ");
                word = Console.ReadLine()!;
            }
            while (!IsValidWord(word));

            return word;
        }

        private static bool IsValidWord(string word)
        {
            string pattern = @"^[A-Za-z]+$";
            bool isValidWord = Regex.IsMatch(word, pattern);
            if (!isValidWord)
            {
                Console.WriteLine("Input word must only contain Alphabets [A-Z or a-z]");
            }

            return isValidWord;
        }
    }
}