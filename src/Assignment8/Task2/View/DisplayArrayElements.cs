using ConsoleTables;

namespace ArrayIndexOutOfRangeException.View
{
    /// <summary>
    /// Contains the method to display the array elements.
    /// </summary>
    public class DisplayArrayElements
    {
        /// <summary>
        /// Represents the method to display the array elements.
        /// </summary>
        /// <param name="array">Represents the array of number as integer.</param>
        /// <param name="arraySize">Represents the array size as integer.</param>
        public static void ViewArrayElements(int[] array, int arraySize)
        {
            ConsoleTable table = new ConsoleTable("Array index", "Array element");
            for (int indexOfArray = 0; indexOfArray < arraySize; indexOfArray++)
            {
                table.AddRow(indexOfArray, array[indexOfArray]);
            }

            table.Write();
        }
    }
}
