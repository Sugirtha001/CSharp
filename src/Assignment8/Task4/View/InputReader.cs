namespace HandlingUnhandledExceptions.View
{
    /// <summary>
    /// It contains the methods to get the user inputs- array size, array element,divisor,dividend.
    /// </summary>
    public static class InputReader
    {
        /// <summary>
        /// This method is used to get the array details as input from the user.
        /// </summary>
        /// <param name="arrayDescription">An array where the elements are stored.</param>
        /// <returns>The array description-array size or divisor or dividend.</returns>
        public static int GetDetails(string arrayDescription)
        {
            int arrayInformation;
            Console.Write("Enter the " + arrayDescription);
            arrayInformation = int.Parse(Console.ReadLine());
            return arrayInformation;
        }

        /// <summary>
        /// This method is used to get the array elements as input from the user.
        /// </summary>
        /// <param name="array">An array where the elements are stored.</param>
        /// <param name="arraySize">It represents the array size.</param>
        public static void GetArrayElements(int[] array, int arraySize)
        {
            for (int indexOfArray = 0; indexOfArray < arraySize; indexOfArray++)
            {
               Console.Write($"Enter the array element {indexOfArray + 1} : ");
               array[indexOfArray] = int.Parse(Console.ReadLine());
            }
        }
    }
}