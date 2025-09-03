using ArrayIndexOutOfRangeException.View;

namespace ArrayIndexOutOfRangeException
{
    /// <summary>
    /// Gets the main entry point of the program.
    /// Contains the main method.
    /// </summary>
    public class Program
    {
        private static ConsoleKeyInfo _readKey;

        /// <summary>
        /// Represents the main entry point of the program.
        /// </summary>
        public static void Main()
        {
            bool isExitLoopSelected = false;
            do
            {
                int arraySize = InputReader.GetInput("array size");
                int[] array = new int[arraySize];
                if (arraySize > 0)
                {
                    InputReader.GetArrayElements(array, arraySize);
                    DisplayArrayElements.ViewArrayElements(array, arraySize);
                    int dividendIndex = InputReader.GetInput("index of dividend ");
                    int divisorIndex = InputReader.GetInput("index of divisor ");
                    ExceptionHandler.HandleException(dividendIndex, divisorIndex, array);
                }
                else
                {
                    Console.WriteLine("array size must be greater than 0.");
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