using System.Text.RegularExpressions;

namespace Task4
{
    /// <summary>
    /// Manages student records by providing methods to add, remove, and display student names along with their grades.
    /// </summary>
    public class StudentInformationManager
    {
        private static Dictionary<string, int> _studentInformation = new Dictionary<string, int>();

        /// <summary>
        /// Adds a new student's name and grade to the student information dictionary.
        /// </summary>
        public static void GetStudentInformation()
        {
            string studentName;
            int grade;
            Console.WriteLine("Enter the name and grade of 5 students :");
            Console.WriteLine("========================================\n");
            for (int i = 0; i < 5; i++)
            {
                do
                {
                    Console.Write("Enter student name: ");
                    studentName = Console.ReadLine()!.Trim();
                }
                while (!IsValidStudentName(studentName));
                bool isValidGrade = false;

                do
                {
                    Console.Write("Enter student grade (1–10): ");
                    string gradeInput = Console.ReadLine()!.Trim();

                    isValidGrade = IsValidGrade(gradeInput, out grade);

                    if (!isValidGrade)
                    {
                        Console.WriteLine("Invalid grade. Please enter a number between 1 and 10.");
                    }
                }
                while (!isValidGrade);


                AddStudentInformation(studentName, grade);
            }
            Console.WriteLine("Student details added successfully.");
        }

        /// <summary>
        /// Displays students name and their grade.
        /// </summary>
        public static void DisplayStudentGrades()
        {
            if (!IsStudentRecordsEmpty())
            {
                foreach (KeyValuePair<string, int> student in _studentInformation)
                {
                    Console.WriteLine("Student name: {0} and grade: {1}", student.Key, student.Value);
                }
            }
        }

        /// <summary>
        /// Removes a student information from the dictionary.
        /// </summary>
        public static void RemoveStudentDetail()
        {
            if (!IsStudentRecordsEmpty())
            {
                DisplayStudentGrades();
                Console.Write("Enter student's name to removed :");
                string student = Console.ReadLine() !;
                if (_studentInformation.ContainsKey(student))
                {
                    _studentInformation.Remove(student);
                    Console.WriteLine("Student detail deleted successfully.");
                }
                else
                {
                    Console.WriteLine("Student record is not found.");
                }
            }
        }
        private static bool AddStudentInformation(string studentName, int grade)
        {
            _studentInformation.Add(studentName, grade);
            bool isStudentInformationAdded = true;
            return isStudentInformationAdded;
        }

        private static bool IsStudentRecordsEmpty()
        {
            bool isStudentRecordsEmpty = false;
            if (_studentInformation.Count == 0)
            {
                Console.WriteLine("Students records are empty.");
                isStudentRecordsEmpty = true;
            }

            return isStudentRecordsEmpty;
        }
        private static bool IsValidStudentName(string studentName)
        {
            bool isValidName = true;
            if (string.IsNullOrWhiteSpace(studentName))
            {
                Console.WriteLine("Name must not be blank or empty.");
                isValidName = false;
            }
            else if (!Regex.IsMatch(studentName, @"^[A-Za-z\s\-]+$"))
            {
                Console.WriteLine("Name must contain only letters, spaces, or hyphens.");
                isValidName = false;
            }
            else if (_studentInformation.ContainsKey(studentName))
            {
                Console.WriteLine($"The name {studentName} already exists. Please enter a different name.");
                isValidName = false;
            }

            return isValidName;
        }
        private static bool IsValidGrade(string input, out int grade)
        {
            bool isValidGrade = false;
            if (int.TryParse(input, out grade) && grade >= 1 && grade <= 10)
            {
                isValidGrade = true;
            }

            return isValidGrade;
        }

    }
}
