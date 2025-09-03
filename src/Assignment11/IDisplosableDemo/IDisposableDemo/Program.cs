namespace IDisposableDemo
{
    /// <summary>
    /// Gets the main entry point of the program.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Gets the main entry point of the program.
        /// </summary>
        public static void Main()
        {
            string filePath = "test.txt";
            using (FileWriter writer = new FileWriter(filePath))
            {
                writer.WriteFile("Hello World.");
            }

            using (var reader = new StreamReader(filePath))
            {
                Console.WriteLine("File content:");
                string content = reader.ReadToEnd();
                Console.WriteLine(content);
            }
        }
    }
}