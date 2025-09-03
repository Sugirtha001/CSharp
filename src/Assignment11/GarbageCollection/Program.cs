namespace GarbageCollection
{
    /// <summary>
    /// Gets the main entry point of the program.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Gets the main entry point of the program.
        /// </summary>
        public static void Main()
        {
            Console.WriteLine("Garbage Collection : ");
            ObjectHandler obj = new ObjectHandler();
            obj.CreateAndDestroyObject();
        }
    }
}