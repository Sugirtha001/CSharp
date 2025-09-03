using ValueAndReferenceType.Controller;
using ValueAndReferenceType.Model;
using ValueAndReferenceType.View;

namespace ValueAndReferenceType
{
    /// <summary>
    /// Gets the main entry point of the program.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Gets the main entry point of the program.
        /// </summary>
        public static void Main()
        {
            int number = 5;
            Person person = new Person { Name = "Sugi" };
            OutputHandler.DisplayOutput("Before modifying the values:", number, person);
            DataModifier.ChangeTheValuesOfValueAndReferenceTypes(number, person);
            OutputHandler.DisplayOutput("After modifying the values:", number, person);
            DataProcessor.CreateArray();
            DataProcessor.PerformCalculationWithLocalData();
            Console.ReadKey();
            Console.ReadKey();
        }
    }
}