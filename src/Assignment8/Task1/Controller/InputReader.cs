namespace DivisionByZeroException.Controller
{
    /// <summary>
    /// Contains the methods to get the valid inputs from user- divisor,dividend.
    /// </summary>
    public class InputReader
    {
        /// <summary>
        /// Represents the methods to get the user inputs - divisor,dividend.
        /// </summary>
        /// <param name="divisionParameters">Represents the division parameters to be displayed on the console.</param>
        /// <returns>The valid dividend or divisor according to parameter it is called.</returns>
        public static int GetValidInput(string divisionParameters)
        {
            int inputNumber;
            bool isValidInput = false;
            do
            {
                Console.Write($"Enter the {divisionParameters} : ");
                if (int.TryParse(Console.ReadLine(), out inputNumber))
                {
                    isValidInput = true;
                }
                else
                {
                    Console.WriteLine("Invalid number.Please enter a valid number.\n");
                }
            }
            while (!isValidInput);
            return inputNumber;
        }
    }
}