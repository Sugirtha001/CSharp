namespace Stack
{
    /// <summary>
    /// Contains method to reverse a word but push, pop operations.
    /// </summary>
    /// <typeparam name="T">The type of elements contained in the stack.</typeparam>
    public static class StackOperator<T>
    {
        private static string reversedWord = string.Empty;

        /// <summary>
        /// Reverses the input sequence by pushing each element onto a stack and popping them in reverse order.
        /// </summary>
        /// <param name="word">Represents the word to be reversed.</param>
        /// <typeparam name="T">The type of elements in the sequence, typically <c>string</c> for words.</typeparam>
        /// <returns>The reversed word.</returns>
        public static string ReverseTheWord<T>(IEnumerable<T> word)
        {
            Stack<T> characters = new Stack<T>();
            foreach (T letter in word!)
            {
                characters.Push(letter);
            }

            do
            {
                T letter = characters.Pop();
                reversedWord += letter;
            }
            while (characters.Count > 0);

            return reversedWord;
       }
    }
}
