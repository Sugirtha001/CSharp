namespace Task6
{
    /// <summary>
    /// Contains methods to print and assign keys and values to the dictionary.
    /// </summary>
    public static class DictionaryHandler
    {
        /// <summary>
        /// Creates a new dictionary <see cref="studentGrdaes"/> and adds student names and their grades.
        /// </summary>
        /// <returns>The read only dictionary with student names and their grades.</returns>
        public static IReadOnlyDictionary<string, int> GenerateDictionary()
        {
            Dictionary<string, int> studentGrades = new Dictionary<string, int>();
            studentGrades.Add("Name1", 8);
            studentGrades.Add("Name2", 10);
            return studentGrades;
        }

        /// <summary>
        /// Displays the student names and their grades.
        /// </summary>
        /// <param name="dictionary">Represents the read only dictionary which contains the student name and grades.</param>
        public static void DisplayDictionary(IReadOnlyDictionary<string, int> dictionary)
        {
            foreach (KeyValuePair<string, int> student in dictionary)
            {
                Console.WriteLine("Student name : {0} and grade: {1}", student.Key, student.Value);
            }
        }
    }
}
