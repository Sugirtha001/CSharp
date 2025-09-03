using Task3.View;

namespace Task3.Controller
{
    /// <summary>
    /// Gets the main entry of the program.
    /// Contains the main method.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Performs LINQ operation to get the Second largest arrayNUmber in the array,and to remove the duplicate elements.
        /// </summary>
        public static void Main()
        {
            int[] array = { 9, 22, 44, 107, 108, 0, 3, 6, 7, 100, 9, 22, 44 };
            int secondLargestNumberInArray = array.OrderByDescending(n => n).Skip(1).First();
            Console.WriteLine($"Second largest arrayNUmber in the array : {secondLargestNumberInArray}");
            int[] uniqueArrayElements = array.Distinct().OrderBy(arrayElement => arrayElement).ToArray();
            Console.WriteLine("Distinct array elements:");
            Console.WriteLine("------------------------");
            ViewTheOutput.DisplayUniqueArrayElements(uniqueArrayElements);
        }
    }
}