using DivisionByZeroException.Controller;

namespace DivisionByZeroException.View
{
    /// <summary>
    /// Gets the main entry point of the program.
    /// Contains the main method.
    /// </summary>
    public static class Program
    {
        private static ConsoleKeyInfo _readKey;

        /// <summary>
        /// Gets the main entry point of the program.
        /// </summary>
        public static void Main()
        {
            bool isExitLoopSelected = false;
            int dividend, divisor;
            do
            {
                dividend = InputReader.GetValidInput("dividend");
                divisor = InputReader.GetValidInput("divisor");
                ExceptionHandler.HandleException(dividend, divisor);
                Console.WriteLine("\nDo you want to exit (Esc) or carry on (Enter)?");
                Console.WriteLine("Press escape to exit, Enter to continue.");
                _readKey = Console.ReadKey(true);
                if (_readKey.Key == ConsoleKey.Escape)
                {
                    isExitLoopSelected = true;
                }
            }
            while (!isExitLoopSelected);
        }
    }
}