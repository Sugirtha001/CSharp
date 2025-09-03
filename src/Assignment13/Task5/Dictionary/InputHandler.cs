namespace Dictionary
{
    /// <summary>
    /// Contains methods to handle user inputs.
    /// </summary>
    public static class InputHandler
    {
        /// <summary>
        /// Gets 5 book titles from the user.
        /// </summary>
        public static void GetStudentDetails()
        {
            string studentName;
            int grade;
            Console.WriteLine("Enter the name and grade of 5 students :");
            Console.WriteLine("=======================================\n");
            for (int i = 0; i < 5; i++)
            {
                do
                {
                    Console.Write($"Enter student name {i + 1}: ");
                    studentName = Console.ReadLine() !;
                }
                while (!IsValidStudentName(studentName));
                bool isValidGrade = false;
                string gradeInput;
                do
                {
                    Console.Write("Enter student grade (1–10): ");
                    gradeInput = Console.ReadLine() !;

                    isValidGrade = IsValidGrade(gradeInput, out grade);

                    if (!isValidGrade)
                    {
                        Console.WriteLine("Invalid grade. Please enter a number between 1 and 10.");
                    }
                }
                while (!isValidGrade);

                StudentInformationManager<string>.AddStudentInformation(studentName, gradeInput);
            }
        }

        private static bool IsValidStudentName(string studentName)
        {
            string specialCharactersAndNumbers = "~`!@#$%^&*()_+}{:><,.';][=-0987654321|/?";
            bool isValidStudentName = true;
            if (string.IsNullOrWhiteSpace(studentName))
            {
                Console.WriteLine("Student name must not be blank or empty.");
                isValidStudentName = false;
            }
            else if (studentName.Any(character => specialCharactersAndNumbers.Contains(character)))
            {
                Console.WriteLine("Student name should not contain any digits or special characters.");
                isValidStudentName = false;
            }
            else if (!StudentInformationManager<string>.IsNewName(studentName))
            {
                isValidStudentName = false;
            }

            return isValidStudentName;
        }

        private static bool IsValidGrade(string input, out int grade)
        {
            bool isValidGrade = false;
            if (int.TryParse(input, out grade) && grade >= 1 && grade <= 10)
            {
                isValidGrade = true;
            }

            grade = -1;
            return isValidGrade;
        }
    }
}
