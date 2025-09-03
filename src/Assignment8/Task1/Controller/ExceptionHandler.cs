namespace DivisionByZeroException.Controller
{
    /// <summary>
    /// Contains the method to handle exception when the divisor is zero.
    /// </summary>
    public static class ExceptionHandler
    {
        /// <summary>
        /// Represents the method to handle exception when the divisor is zero.
        /// </summary>
        /// <param name="dividend">Represents the dividend, the user have entered.</param>
        /// <param name="divisor">Represents the divisor, the user have entered.</param>
        public static void HandleException(int dividend, int divisor)
        {
            try
            {
                Console.WriteLine("Division");
                Console.WriteLine("--------");
                Console.WriteLine($"\n{dividend}/{divisor} = {dividend / divisor}");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("\nAn exception occurred: Attempted to divide by zero. ");
            }
            finally
            {
                Console.WriteLine("\nTry Catch block is executed.");
            }
        }
    }
}
