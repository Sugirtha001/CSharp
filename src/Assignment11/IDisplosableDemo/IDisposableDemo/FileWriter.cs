namespace IDisposableDemo
{
    /// <summary>
    /// Handles unmanaged file resources.
    /// </summary>
    public class FileWriter : IDisposable
    {
        private StreamWriter _writer;

        /// <summary>
        /// Initializes a new instance of the <see cref="FileWriter"/> class.
        /// </summary>
        /// <param name="filePath">Represents the location of the file.</param>
        public FileWriter(string filePath)
        {
            this._writer = new StreamWriter(filePath);
        }

        /// <summary>
        /// Writes text to the file
        /// </summary>
        /// <param name="text">Represents the text to be written in file.</param>
        public void WriteFile(string text)
        {
            this._writer.WriteLine(text);
        }

        /// <summary>
        /// Closes and disposes the writer to free resources.
        /// </summary>
        public void Dispose()
        {
            this._writer.Close();
            this._writer.Dispose();
        }
    }
}
