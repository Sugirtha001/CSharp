using Task3.Model;

namespace Task3.View
{
    /// <summary>
    /// It contains the methods to get the user inputs- array size, array element,divisor,dividend.
    /// </summary>
    public static class InputReader
    {
        private static readonly char[] SpecialCharacters = "!@#$%^&*()_+=|/~`".ToCharArray();

        /// <summary>
        /// This method is used to get the array details as input from the user.
        /// </summary>
        /// <param name="arrayDescription">An array where the elements are stored.</param>
        /// <returns>The array description.</returns>
        public static int GetDetails(string arrayDescription)
        {
            string arrayInformation;
            do
            {
                Console.Write("\nEnter the " + arrayDescription);
                try
                {
                    arrayInformation = Console.ReadLine();
                    CheckForNullOrEmpty(arrayInformation);
                    CheckForCharacter(arrayInformation);
                    CheckForNegative(arrayInformation);
                    break;
                }
                catch (InvalidUserInputException message)
                {
                    Console.WriteLine(message.Message);
                }
            }
            while (true);

            return int.Parse(arrayInformation);
        }

        /// <summary>
        /// This method is used to get the array elements as input from the user.
        /// </summary>
        /// <param name="array">An array where the elements are stored.</param>
        /// <param name="arraySize">It represents the array size.</param>
        public static void GetArrayElements(int[] array, int arraySize)
        {
            string arrayNumber;
            Console.WriteLine("Enter the elements of array:");
            Console.WriteLine("----------------------------");
            for (int indexOfArray = 0; indexOfArray < arraySize; indexOfArray++)
            {
                do
                {
                    Console.Write($"Enter the array element {indexOfArray + 1}");
                    try
                    {
                        arrayNumber = Console.ReadLine();
                        CheckForNullOrEmpty(arrayNumber);
                        CheckForCharacter(arrayNumber);
                        array[indexOfArray] = int.Parse(arrayNumber);
                        break;
                    }
                    catch (InvalidUserInputException message)
                    {
                        Console.WriteLine(message.Message);
                    }
                }
                while (true);
            }
        }

        /// <summary>
        /// This method is used to validate the users input and throw an error message at console.
        /// </summary>
        /// <param name="arrayInformation">It represents the array information.</param>
        public static void CheckForNegative(string arrayInformation)
        {
            int arrayNumber = int.Parse(arrayInformation);
            if (arrayNumber < 0)
            {
                throw new InvalidUserInputException("Input must not be less than 0.");
            }
        }

        /// <summary>
        /// This method is used to validate the users input whether it contains any characters or not and throw an error message at console.
        /// </summary>
        /// <param name="arrayNumber">It represents the array information to be validated.</param>
        public static void CheckForCharacter(string arrayNumber)
        {
            foreach (var character in arrayNumber)
            {
                if (char.IsLetter(character))
                {
                    throw new InvalidUserInputException("Input must not be contain a character.");
                }
            }
        }

        /// <summary>
        /// This method is used to validate the users input whether it contains any characters or not and throw an error message at console.
        /// </summary>
        /// <param name="a">It represents the array information to be validated.</param>
        public static void CheckForNullOrEmpty(string a)
        {
            if (a.IndexOfAny(SpecialCharacters) != -1)
            {
                throw new InvalidUserInputException("Input must contain any special characters.");
            }
            else if (string.IsNullOrEmpty(a) || string.IsNullOrWhiteSpace(a))
            {
                throw new InvalidUserInputException("Input must not be empty");
            }
        }
    }
}