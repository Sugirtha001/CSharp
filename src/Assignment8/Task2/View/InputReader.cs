namespace ArrayIndexOutOfRangeException
{
    /// <summary>
    /// Contains the methods to get the user inputs- array size,divisor,dividend.
    /// </summary>
    public class InputReader
    {
        /// <summary>
        /// Gets the array details as input from the user - array size,divisor,dividend.
        /// </summary>
        /// <param name="arrayParameterDescription">An array where the elements are stored.</param>
        /// <returns>The array size or divider or divisor according to the method called.</returns>
        public static int GetInput(string arrayParameterDescription)
        {
            int arrayInformation;
            bool isInformationRead = false;
            do
            {
                Console.Write("\nEnter the " + arrayParameterDescription + ":");
                if (int.TryParse(Console.ReadLine(), out arrayInformation) && arrayInformation >= 0)
                {
                    isInformationRead = true;
                }
                else
                {
                    Console.WriteLine("Invalid " + arrayParameterDescription);
                }
            }
            while (!isInformationRead);
            return arrayInformation;
        }

        /// <summary>
        /// This method is used to get the array elements as input from the user.
        /// </summary>
        /// <param name="array">An array where the elements are stored.</param>
        /// <param name="arraySize">Represents the size of array.</param>
        public static void GetArrayElements(int[] array, int arraySize)
        {
            Console.WriteLine("\nEnter the elements of array:");
            Console.WriteLine("-----------------------------");
            for (int indexOfArray = 0; indexOfArray < arraySize; indexOfArray++)
            {
                bool isIArrayElementRead = false;
                do
                {
                    if (int.TryParse(Console.ReadLine(), out array[indexOfArray]))
                    {
                        isIArrayElementRead = true;
                    }
                    else
                    {
                        Console.WriteLine("\nInvalid array element.");
                    }
                }
                while (!isIArrayElementRead);
            }
        }
    }
}