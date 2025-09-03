namespace BasicCalculator.Controller
{
    /// <summary>
    /// Contains the methods to perform arithmetic operations-Addition, Subtractions, Multiplication, Division.
    /// </summary>
    public static class MathUtils
    {
        /// <summary>
        /// Performs addition of two numbers and returns the result.
        /// </summary>
        /// <param name="operand1">The first number to add.</param>
        /// <param name="operand2">The second number to add.</param>
        /// <returns>The sum of <paramref name="operand1"/> and <paramref name="operand2"/>.</returns>
        public static double AddNumbers(double operand1, double operand2)
        {
            return Math.Round(operand1 + operand2, 2);
        }

        /// <summary>
        /// Performs subtraction of two numbers and returns the result.
        /// </summary>
        /// <param name="operand1">The number from which to subtract.</param>
        /// <param name="operand2">The number to subtract.</param>
        /// <returns>The result of <paramref name="operand1"/> minus <paramref name="operand2"/>.</returns>
        public static double SubtractNumbers(double operand1, double operand2)
        {
            return Math.Round(operand1 - operand2, 2);
        }

        /// <summary>
        /// Performs multiplication of two numbers and returns the result.
        /// </summary>
        /// <param name="operand1">The first number to multiply.</param>
        /// <param name="operand2">The second number to multiply.</param>
        /// <returns>The product of <paramref name="operand1"/> and <paramref name="operand2"/>.</returns>
        public static double MultiplyNumbers(double operand1, double operand2)
        {
            return Math.Round(operand1 * operand2, 2);
        }

        /// <summary>
        /// Performs division of two numbers and returns the result.
        /// </summary>
        /// <param name="operand1">The dividend (number to be divided).</param>
        /// <param name="operand2">The divisor (number by which to divide).</param>
        /// <returns>The result of <paramref name="operand1"/> divided by <paramref name="operand2"/>.</returns>
        public static double DivideNumbers(double operand1, double operand2)
        {
                return Math.Round(operand1 / operand2, 2);
        }
    }
}
