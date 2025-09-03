using System.Text.RegularExpressions;

namespace Task2
{
    /// <summary>
    /// Contains the main method, which serves as the entry point of the application.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// The entry point of the application.
        /// The method marks the beginning of the program execution.
        /// Prompts the user to enter a valid word (letters only, no digits or spaces).
        /// Then stores each character of the word in a stack.
        /// The stack is used to reverse the word by performing push and pop operations.
        /// </summary>
        public static void Main()
        {
            string word;
            string reversedWord;
            Stack<char> characters = new Stack<char>();
            word = GetInputWord();
            PushCharacters(characters, word);
            reversedWord = PopCharacters(characters);
            Console.WriteLine($"\nWord : {word}");
            Console.WriteLine($"Reversed word : {reversedWord}");
        }

        private static string GetInputWord()
        {
            string word;
            do
            {
                Console.Write("Enter a word : ");
                word = Console.ReadLine() !;
            }
            while (!IsValidWord(word));

            return word;
        }

        private static Stack<char> PushCharacters(Stack<char> characters, string word)
        {
            foreach (char letter in word!)
            {
                characters.Push(letter);
            }

            return characters;
        }

        private static string PopCharacters(Stack<char> characters)
        {
            string reversedWord = string.Empty;
            do
            {
                char letter = characters.Pop();
                reversedWord += letter;
            }
            while (characters.Count > 0);
            return reversedWord;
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