using BasicCalculator.Controller;

namespace Assignments
{
    /// <summary>
    /// Gets the main entry point of the Program.
    /// </summary>
    public static class OutputHandler
    {
        /// <summary>
        /// Gets the main entry point of the program.
        /// </summary>
        public static void Main()
        {
            bool isExitSelected = false;
            while (!isExitSelected)
            {
                Console.WriteLine("Basic Calculator :");
                Console.WriteLine("==================");
                double operand1, operand2;
                Console.WriteLine("\n -----------------------------");
                Console.WriteLine("|Select :                     |");
                Console.WriteLine("|         [1]-Addition        |");
                Console.WriteLine("|         [2]-Subtraction     |");
                Console.WriteLine("|         [3]-Multiplication  |");
                Console.WriteLine("|         [4]-Division.       |");
                Console.WriteLine("|         [0]-Exit            |");
                Console.WriteLine(" -----------------------------");
                Console.Write("\nEnter your choice : ");
                if (int.TryParse(Console.ReadLine(), out int userChoice))
                {
                    operand1 = InputHandler.GetOperand();
                    operand2 = InputHandler.GetOperand();
                    switch (userChoice)
                    {
                        case 1:
                            Console.WriteLine($"{operand1} + {operand2} =  {MathUtils.AddNumbers(operand1, operand2)} ");
                            break;
                        case 2:
                            Console.WriteLine($"{operand1} - {operand2} =  {MathUtils.SubtractNumbers(operand1, operand2)}");
                            break;
                        case 3:
                            Console.WriteLine($"{operand1} * {operand2} =  {MathUtils.MultiplyNumbers(operand1, operand2)}");
                            break;
                        case 4:
                            if (operand2 != 0)
                            {
                                Console.WriteLine($"{operand1} / {operand2} =  {MathUtils.DivideNumbers(operand1, operand2)} ");
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Divisor must not be zero.\n");
                                Console.ResetColor();
                            }

                            break;
                        case 0:
                            isExitSelected = true;
                            break;
                        default:
                            Console.WriteLine("Invalid input.Please select the numbers between 1-4 to perform arithmetic operations or 0 to exit.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input.Please select the numbers between 1-4 to perform arithmetic operations or 0 to exit.");
                }
            }
        }
    }
}