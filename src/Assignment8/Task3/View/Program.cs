using Task3.Controller;

namespace Task3.View
{
    /// <summary>
    /// Gets the main entry point of the program.
    /// It contains the main method.
    /// </summary>
    public static class Program
    {
        private static ConsoleKeyInfo _readKey;

        /// <summary>
        /// It is the entry point of the program.
        /// </summary>
        public static void Main()
        {
            bool isExitLoopSelected = false;
            do
            {
                int arraySize = InputReader.GetDetails("array size : ");
                int[] array = new int[arraySize];
                if (arraySize > 0)
                {
                    InputReader.GetArrayElements(array, arraySize);
                    DisplayArrayElements.ViewArrayElements(array, arraySize);
                    int dividendIndex = InputReader.GetDetails("index of dividend : ");
                    int divisorIndex = InputReader.GetDetails("index of divisor : ");

                    ExceptionHandler.HandleException(dividendIndex, divisorIndex, array);
                }
                else
                {
                    Console.WriteLine("Array index must not be 0.");
                }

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