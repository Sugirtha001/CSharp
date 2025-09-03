using ConsoleTables;

namespace HandlingUnhandledExceptions.View
{
    /// <summary>
    /// It contains the method to display the array elements,
    /// </summary>
    public class DisplayArrayElements
    {
        /// <summary>
        /// It contains the method to display the array elements,
        /// </summary>
        /// <param name="array">It represents the array of number as integer.</param>
        /// <param name="arraySize">It represents the array size as integer.</param>
        public static void ViewArrayElements(int[] array, int arraySize)
        {
            var table = new ConsoleTable("Array index", "Array element");
            for (int indexOfArray = 0; indexOfArray < arraySize; indexOfArray++)
            {
                table.AddRow(indexOfArray, array[indexOfArray]);
            }

            table.Write();
        }
    }
}
