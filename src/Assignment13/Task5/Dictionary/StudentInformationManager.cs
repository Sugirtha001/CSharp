namespace Dictionary
{
    /// <summary>
    /// Manages student records by providing methods to add, remove, and display student names along with their grades.
    /// </summary>
    /// <typeparam name="T">Represents the tpe of dictionary.</typeparam>
    public class StudentInformationManager<T>
    {
        private static Dictionary<T, T> _studentInformation = new Dictionary<T, T>();

        /// <summary>
        /// Adds a new student's name and grade to the student information dictionary.
        /// </summary>
        /// <param name="studentName">Represents the name of the student,</param>
        /// <param name="grade">Represents the grade of the student.</param>
        public static void AddStudentInformation(T studentName, T grade)
        {
            _studentInformation.Add(studentName, grade);
        }

        /// <summary>
        /// Displays students name and their grade.
        /// </summary>
        public static void DisplayStudentGrades()
        {
                foreach (KeyValuePair<T, T> student in _studentInformation)
                {
                    Console.WriteLine("Student name : {0} and Grade: {1}", student.Key, student.Value);
                }
        }

        /// <summary>
        /// Removes a student information from the dictionary.
        /// </summary>
        /// <param name="student">Represents the name of the student to be removed from the dictionary.</param>
        public static void RemoveStudentDetail(T student)
        {
            if (!IsStudentRecordsEmpty())
            {
                DisplayStudentGrades();
                Console.Write("Enter student's name to removed :");
                if (_studentInformation.ContainsKey(student))
                {
                    _studentInformation.Remove(student);
                }
                else
                {
                    Console.WriteLine($"{student} is not found.");
                }
            }
        }

        /// <summary>
        /// Checks the students records are empty or not.
        /// </summary>
        /// <returns>True , when student records are empty, otherwise false.</returns>
        public static bool IsStudentRecordsEmpty()
        {
            bool isStudentRecordsEmpty = false;
            if (_studentInformation.Count == 0)
            {
                Console.WriteLine("Students records are empty.");
                isStudentRecordsEmpty = true;
            }

            return isStudentRecordsEmpty;
        }

        /// <summary>
        /// Checks whether the student name already exists or not.
        /// </summary>
        /// <param name="studentName">Represents the name of the student entered by user.</param>
        /// <returns>True, when the student name is new, otherwise false.</returns>
        public static bool IsNewName(T studentName)
        {
            bool isNewName = true;
            if (_studentInformation.ContainsKey(studentName))
            {
                isNewName = false;
                Console.WriteLine($"{studentName} already exists.");
            }

            return isNewName;
        }
    }
}
