namespace ArrayIndexOutOfRangeException
{
    /// <summary>
    /// Contains the method to handle exceptions - division by zero and array index out of range exception.
    /// </summary
    public class ExceptionHandler
    {
        /// <summary>
        /// Contains the try catch block and handle the exceptions - division by zero and array index out of range exception.
        /// </summary>
        /// <param name="dividendIndex">The index of the array element which is to be the dividend.</param>
        /// <param name="divisorIndex">The index of the array element which is to be the divisor.</param>
        /// <param name="array">An array where the elements are stored.</param>
        public static void HandleException(int dividendIndex, int divisorIndex, int[] array)
        {
            try
            {
                Console.WriteLine($"{array[dividendIndex]}/{array[divisorIndex]}={array[dividendIndex] / array[divisorIndex]}");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("\nAn exception occurred: Attempted to divide by zero");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("\nAn exception occurred: Index out of range.");
            }
            finally
            {
                Console.WriteLine("\nThe try catch block is executed");
            }
        }
    }
}