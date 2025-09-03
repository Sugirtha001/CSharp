namespace ValueAndReferenceType.Controller
{
    /// <summary>
    /// Contains methods to process value type and reference type data.
    /// </summary>
    public static class DataProcessor
    {
        /// <summary>
        /// Creates new array.
        /// </summary>
        public static void CreateArray()
        {
            int arraySize = 1000000000;
            int[] array = new int[arraySize];
            for (int index = 0; index < arraySize; index++)
            {
                array[index] = index;
            }

            Console.ReadKey();
            Console.WriteLine("Created array.");
        }

        /// <summary>
        /// Performs calculation with local data.
        /// </summary>
        public static void PerformCalculationWithLocalData()
        {
            int number1 = 1, number2 = 2, number3 = 3, number4 = 4, number5 = 5, number6 = 6, number7 = 7, number8 = 8, number9 = 9;
            int number10 = 1, number11 = 2, number12 = 3, number13 = 4, number14 = 5, number15 = 6, number16 = 7, number17 = 8, number18 = 9;
            double sum = number1 + number2 + number3 + number4 + number5 + number6 + number7 + number8 + number9 + number10 + number11 + number12 + number13 + number14 + number15 + number16 + number17 + number1 + number18;
            Console.WriteLine(sum);
            Console.ReadKey();
        }
    }
}
