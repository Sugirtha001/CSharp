using ValueAndReferenceType.Model;

namespace ValueAndReferenceType.View
{
    /// <summary>
    /// Contains methods to display the output.
    /// </summary>
    public static class OutputHandler
    {
        /// <summary>
        /// Display the data of value and reference type before and after modification
        /// </summary>
        /// <param name="outputDescription">Represents the output description to be displayed.</param>
        /// <param name="number">Represents the the data of value type as integer.</param>
        /// <param name="person">Represents the the data of reference type.</param>
        public static void DisplayOutput(string outputDescription, int number, Person person)
        {
            Console.WriteLine($"\n{outputDescription}");
            Console.WriteLine("============================\n");
            Console.WriteLine($"Reference type : Name of the person : {person.Name}");
            Console.WriteLine($"Value type     : Number 1           : {number}");
        }
    }
}
