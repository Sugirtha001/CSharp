using System.ComponentModel.Design;

namespace BasicCalculator.Controller
{
    /// <summary>
    /// Contains the method to get the operands as input from the user.
    /// </summary>
    public static class InputHandler
    {
        /// <summary>
        /// Gets the operands as input from user to perform addition or subtraction  or multiplication or division.
        /// </summary>
        /// <returns>The valid input from user to perform basic Arithmetic operation on user choice. </returns>
        public static double GetOperand()
        {
            double operand = 0;
            bool isValidOperand = false;
            while (!isValidOperand)
            {
                Console.Write("Enter the input number to perform arithmetic operation : ");
                if (double.TryParse(Console.ReadLine(), out double inputNumber))
                {
                    operand = inputNumber;
                    isValidOperand = true;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input.Please Enter a valid input.\n");
                    Console.ResetColor();
                }
            }

            return operand;
        }
    }
}
