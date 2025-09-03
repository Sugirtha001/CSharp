namespace Dictionary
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
            string studentName;
            bool isExitSelected = false;
            do
            {
                Console.WriteLine("Select :");
                Console.WriteLine("         [1]-Add 5 students names and their grade");
                Console.WriteLine("         [2]-Remove a student information");
                Console.WriteLine("         [3]-View students and their grades");
                Console.WriteLine("         [0]-Exit");
                Console.Write("Enter : ");
                if (int.TryParse(Console.ReadLine(), out userChoice))
                {
                    switch (userChoice)
                    {
                        case 1:
                            InputHandler.GetStudentDetails();
                            break;
                        case 2:
                            if (!StudentInformationManager<string>.IsStudentRecordsEmpty())
                            {
                                studentName = Console.ReadLine() !;
                                StudentInformationManager<string>.RemoveStudentDetail(studentName);
                                Console.WriteLine($"student detail deleted successfully.");
                            }

                            break;
                        case 3:
                            if (!StudentInformationManager<string>.IsStudentRecordsEmpty())
                            {
                                StudentInformationManager<string>.DisplayStudentGrades();
                            }

                            break;
                        case 0:
                            isExitSelected = true;
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please enter only the choice displayed above.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please enter only the choice displayed above.");
                }
            }
            while (!isExitSelected);
        }
    }
}