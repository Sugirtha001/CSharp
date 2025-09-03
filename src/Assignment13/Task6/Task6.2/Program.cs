namespace Task6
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
            IReadOnlyDictionary<string, int> dictionary = DictionaryHandler.GenerateDictionary();
            DictionaryHandler.DisplayDictionary(dictionary);

            // dictionary["Aaa"] = 111;
            // Cannot assign value to 'dictionary["Aaa"]' because 'dictionary' is of type IReadOnlyDictionary, which does not support modification.
        }
    }
}