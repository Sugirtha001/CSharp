namespace Task1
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
            MemoryEater me = new MemoryEater();
            me.Allocate();
        }
     }
}