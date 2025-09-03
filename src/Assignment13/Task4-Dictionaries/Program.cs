namespace Task4
{
    /// <summary>
    /// Contains the main method, which serves as the entry point of the application.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// The entry point of the application.
        /// The method marks the beginning of the program execution.
        /// </summary>
        public static void Main()
        {
            int userChoice;
            bool isExitSelected = false;
            do
            {
                Console.WriteLine("\nSelect :");
                Console.WriteLine("         [1]-Add 5 students names and their grade");
                Console.WriteLine("         [2]-Remove a student information");
                Console.WriteLine("         [3]-View students and their grades");
                Console.WriteLine("         [0]-Exit");
                Console.Write("\nEnter : ");
                if (int.TryParse(Console.ReadLine(), out userChoice))
                {
                    switch (userChoice)
                    {
                        case 1:
                            StudentInformationManager.GetStudentInformation();
                            break;
                        case 2:
                            StudentInformationManager.RemoveStudentDetail();
                            break;
                        case 3:
                            StudentInformationManager.DisplayStudentGrades();
                            break;
                        case 0:
                            isExitSelected = true;
                            break;
                        default:
                            Console.WriteLine("\nInvalid choice. Please enter between [1-3] to perform necessary operation or 0 to exit.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("\nInvalid choice. Please enter between [1-3] to perform necessary operation or 0 to exit.");
                }
            }
            while (!isExitSelected);
        }
    }
}