namespace Task3.View
{
    /// <summary>
    /// Contains the method to display the unique array elements.
    /// </summary>
    public class ViewTheOutput
    {
        /// <summary>
        /// Display's the unique array elements.
        /// </summary>
        /// <param name="uniqueArrayElements">An array that contains only unique array elements.</param>
        public static void DisplayUniqueArrayElements(int[] uniqueArrayElements)
        {
            foreach (var arrayNUmber in uniqueArrayElements)
            {
                Console.WriteLine(arrayNUmber);
            }
        }
    }
}
